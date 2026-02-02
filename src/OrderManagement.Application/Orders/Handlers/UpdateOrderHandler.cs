using MediatR;
using MongoDB.Driver;
using OrderManagement.Application.Common;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Orders.Commands;
using OrderManagement.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.Application.Orders.Handlers;
public class UpdateOrderHandler : IRequestHandler<UpdateOrderCommand, Result<bool>>
{
    private readonly IOrderRepository _repository;
    private readonly IMongoCollection<OrderResponse> _mongoCollection;

    public UpdateOrderHandler(IOrderRepository repository, IMongoDatabase mongoDatabase)
    {
        _repository = repository;
        _mongoCollection = mongoDatabase.GetCollection<OrderResponse>("Orders");
    }

    public async Task<Result<bool>> Handle(UpdateOrderCommand request, CancellationToken ct)
    {
        var order = await _repository.GetByIdAsync(request.Id);
        if (order == null) return Result<bool>.Failure("Pedido não encontrado.");

        // Regra de Negócio: Por exemplo, atualizar o status
        // Aqui você poderia implementar métodos no domínio para validar a transição de status
        //order.UpdateStatus(request.NewStatus);

        await _repository.UpdateAsync(order);

        var updateDefinition = Builders<OrderResponse>.Update
            .Set(x => x.Status, request.NewStatus.ToString());

        await _mongoCollection.UpdateOneAsync(x => x.Id == request.Id, updateDefinition, cancellationToken: ct);

        return Result<bool>.Ok(true);
    }
}