using MediatR;
using MongoDB.Driver;
using OrderManagement.Application.Common;
using OrderManagement.Application.Orders.Commands;
using OrderManagement.Application.Orders.DTOs;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces.Repositories;

namespace OrderManagement.Application.Orders.Handlers;
public class UpdateOrderHandler : IRequestHandler<UpdateOrderCommand, Result<bool>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMongoCollection<OrderDetailResponse> _mongoCollection;

    public UpdateOrderHandler(IOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        IMongoDatabase mongoDatabase)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _mongoCollection = mongoDatabase.GetCollection<OrderDetailResponse>("Orders");
    }

    public async Task<Result<bool>> Handle(UpdateOrderCommand request, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id);
        if (order == null) return Result<bool>.Failure("Pedido não encontrado.");

        var validatedItems = new List<(Product product, int quantity)>();
        foreach (var itemReq in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(itemReq.ProductId);
            if (product == null) return Result<bool>.Failure($"Produto {itemReq.ProductId} não existe.");
            validatedItems.Add((product, itemReq.Quantity));
        }

        order.UpdateOrderData(request.NewStatus, validatedItems);
        order.SetRowVersion(Convert.FromBase64String("0x00000000000007D2"));

        await _orderRepository.UpdateAsync(order);

        var customer = await _customerRepository.GetByIdAsync(order.CustomerId);

        var updatedReadModel = new OrderDetailResponse(
            order.Id,
            order.OrderDate,
            order.TotalAmount,
            order.Status.ToString(),
            order.Items.Select(i => new OrderItemDto(
                i.ProductId, i.ProductName, i.Quantity, i.UnitPrice, i.TotalPrice)).ToList()
        );

        await _mongoCollection.ReplaceOneAsync(
            x => x.Id == request.Id,
            updatedReadModel,
            new ReplaceOptions { IsUpsert = true },
            ct);

        return Result<bool>.Ok(true);
    }
}