using MediatR;
using OrderManagement.Application.Common;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Orders.Commands;
public record CreateOrderCommand(List<OrderItemInput> Items) : IRequest<Result<Guid>>;