using MediatR;
using MongoDB.Driver;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Orders.Queries;
using System.Data;
using Dapper;

namespace OrderManagement.Application.Orders.Handlers;
public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, IEnumerable<OrderResponse>>
{
    private readonly IMongoCollection<OrderResponse> _collection;
    private readonly IDbConnection _dbConnection;

    public GetOrdersQueryHandler(IMongoDatabase database, IDbConnection dbConnection)
    {
        _collection = database.GetCollection<OrderResponse>("Orders");
        _dbConnection = dbConnection;
    }

    public async Task<IEnumerable<OrderResponse>> Handle(GetOrdersQuery request, CancellationToken ct)
    {
        var results = await _collection.Find(_ => true).ToListAsync(ct);

        if (results.Any()) return results;

        const string sql = "SELECT Id, TotalAmount, Status FROM Orders";
        return await _dbConnection.QueryAsync<OrderResponse>(sql);
    }
}