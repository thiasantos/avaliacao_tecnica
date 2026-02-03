using MediatR;
using MongoDB.Driver;
using OrderManagement.Application.Common;
using OrderManagement.Application.Orders.Commands;
using OrderManagement.Application.Orders.DTOs;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces.Repositories;

namespace OrderManagement.Application.Orders.Handlers;
public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IMongoCollection<OrderDetailResponse> _mongoCollection;

    public CreateOrderHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        ICustomerRepository customerRepository,
        IMongoDatabase mongoDatabase)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _customerRepository = customerRepository;
        _mongoCollection = mongoDatabase.GetCollection<OrderDetailResponse>("Orders");
    }

    public async Task<Result<Guid>> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var fixedCustomerId = Guid.Parse("2527b5cd-afe1-4f21-9895-35b840bf8080");
        var customer = await _customerRepository.GetByIdAsync(fixedCustomerId);

        if (customer == null) return Result<Guid>.Failure("Cliente base não configurado.");

        var order = new Order(customer.Id);

        var items = request.Items
            .GroupBy(x => x.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Quantity = g.Sum(x => x.Quantity)
            })
            .ToList();

        foreach (var itemRequest in items)
        {
            var product = await _productRepository.GetByIdAsync(itemRequest.ProductId);
            if (product == null) return Result<Guid>.Failure($"Produto {itemRequest.ProductId} não encontrado.");

            order.AddItem(product, itemRequest.Quantity);
        }

        await _orderRepository.AddAsync(order);

        var orderReadModel = new OrderDetailResponse(
            order.Id,
            order.OrderDate,
            order.TotalAmount,
            order.Status.ToString(),
            order.Items.Select(i => new OrderItemDto(
                i.ProductId,
                i.ProductName,
                i.Quantity,
                i.UnitPrice,
                i.TotalPrice)).ToList()
        );

        await _mongoCollection.InsertOneAsync(orderReadModel, cancellationToken: ct);

        return Result<Guid>.Ok(order.Id);
    }
}