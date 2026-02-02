using MediatR;
using MongoDB.Driver;
using OrderManagement.Application.Common;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Orders.Commands;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces.Repositories;

namespace OrderManagement.Application.Orders.Handlers;
public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
    private readonly IOrderRepository _repository;
    private readonly IProductRepository _productRepository;
    private readonly IMongoCollection<OrderResponse> _mongoCollection;

    public CreateOrderHandler(
        IOrderRepository repository,
        IProductRepository productRepository,
        IMongoDatabase mongoDatabase)
    {
        _repository = repository;
        _productRepository = productRepository;
        _mongoCollection = mongoDatabase.GetCollection<OrderResponse>("Orders");
    }

    public async Task<Result<Guid>> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var fixedCustomerId = Guid.Parse("D1A2B3C4-E5F6-7890-ABCD-EF1234567890");
        var order = new Order(fixedCustomerId);

        foreach (var item in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null) return Result<Guid>.Failure("Produto não encontrado.");
            order.AddItem(product, item.Quantity);
        }

        await _repository.AddAsync(order);
        
        var orderReadModel = new OrderResponse(
            order.Id,
            order.TotalAmount,
            order.Status.ToString()
        );

        await _mongoCollection.InsertOneAsync(orderReadModel, cancellationToken: ct);

        return Result<Guid>.Ok(order.Id);
    }
}