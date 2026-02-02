using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Orders.Queries;
public record GetOrdersQuery() : IRequest<IEnumerable<OrderResponse>>;