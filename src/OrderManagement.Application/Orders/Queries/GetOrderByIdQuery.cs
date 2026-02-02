using MediatR;
using OrderManagement.Application.Common;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Orders.Queries;
public record GetOrderByIdQuery(Guid Id) : IRequest<Result<OrderResponse>>;