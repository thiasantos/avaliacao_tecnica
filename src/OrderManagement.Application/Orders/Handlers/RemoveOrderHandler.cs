using MediatR;
using MongoDB.Driver;
using OrderManagement.Application.Common;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Orders.Commands;
using OrderManagement.Domain.Interfaces.Repositories;

namespace OrderManagement.Application.Orders.Handlers;
public class RemoveOrderHandler : IRequestHandler<RemoveOrderCommand, Result<bool>>
{
    private readonly IOrderRepository _repository; // SQL
    private readonly IMongoCollection<OrderResponse> _mongoCollection; // NoSQL

    public RemoveOrderHandler(IOrderRepository repository, IMongoDatabase mongoDatabase)
    {
        _repository = repository;
        _mongoCollection = mongoDatabase.GetCollection<OrderResponse>("Orders");
    }

    public async Task<Result<bool>> Handle(RemoveOrderCommand request, CancellationToken ct)
    {
        await _repository.RemoveAsync(request.Id);
        
        await _mongoCollection.DeleteOneAsync(x => x.Id == request.Id, ct);

        return Result<bool>.Ok(true);
    }
}