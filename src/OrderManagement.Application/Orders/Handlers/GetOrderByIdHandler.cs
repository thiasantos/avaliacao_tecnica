using Dapper;
using MediatR;
using MongoDB.Driver;
using OrderManagement.Application.Common;
using OrderManagement.Application.Orders.DTOs;
using OrderManagement.Application.Orders.Queries;
using System.Data;

namespace OrderManagement.Application.Orders.Handlers;
public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, Result<OrderDetailResponse>>
{
    private readonly IMongoCollection<OrderDetailResponse> _ordersCollection;
    private readonly IDbConnection _dbConnection;

    public GetOrderByIdHandler(IMongoClient mongoClient, IDbConnection dbConnection)
    {
        var database = mongoClient.GetDatabase("OrderReadDb");
        _ordersCollection = database.GetCollection<OrderDetailResponse>("Orders");
        _dbConnection = dbConnection;
    }

    public async Task<Result<OrderDetailResponse>> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var order = await _ordersCollection.Find(x => x.Id == request.Id).FirstOrDefaultAsync(ct);

        if (order == null)
        {
            const string sql = "SELECT Id, TotalAmount, CAST(Status AS NVARCHAR(50)) AS Status FROM Orders WHERE Id = @Id";
            order = await _dbConnection.QueryFirstOrDefaultAsync<OrderDetailResponse>(sql, new { request.Id });
        }

        return order != null ? Result<OrderDetailResponse>.Ok(order) : Result<OrderDetailResponse>.Failure("Pedido não encontrado.");
    }
}