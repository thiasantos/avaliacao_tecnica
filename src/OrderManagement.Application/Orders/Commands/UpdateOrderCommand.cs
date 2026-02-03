using MediatR;
using OrderManagement.Application.Common;
using OrderManagement.Application.DTOs;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Orders.Commands;
public record UpdateOrderCommand(Guid Id, List<OrderItemInput> Items, OrderStatus NewStatus) : IRequest<Result<bool>>;