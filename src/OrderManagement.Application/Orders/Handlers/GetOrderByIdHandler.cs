using System.Data;
using Dapper;
using MediatR;
using MongoDB.Driver;
using OrderManagement.Application.Common;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Orders.Queries;

namespace OrderManagement.Application.Orders.Handlers;
public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, Result<OrderResponse>>
{
    private readonly IMongoCollection<OrderResponse> _ordersCollection;
    private readonly IDbConnection _dbConnection;

    public GetOrderByIdHandler(IMongoClient mongoClient, IDbConnection dbConnection)
    {
        var database = mongoClient.GetDatabase("OrderReadDb");
        _ordersCollection = database.GetCollection<OrderResponse>("Orders");
        _dbConnection = dbConnection;
    }

    public async Task<Result<OrderResponse>> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var order = await _ordersCollection.Find(x => x.Id == request.Id).FirstOrDefaultAsync(ct);

        if (order == null)
        {
            // Fallback opcional com Dapper no SQL Server se o Mongo estiver dessincronizado
            const string sql = "SELECT * FROM Orders WHERE Id = @Id";
            order = await _dbConnection.QueryFirstOrDefaultAsync<OrderResponse>(sql, new { request.Id });
        }

        return order != null ? Result<OrderResponse>.Ok(order) : Result<OrderResponse>.Failure("Pedido não encontrado.");
    }
}