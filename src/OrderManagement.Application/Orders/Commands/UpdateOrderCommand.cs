using MediatR;
using OrderManagement.Application.Common;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Orders.Commands;
public record UpdateOrderCommand(Guid Id, OrderStatus NewStatus) : IRequest<Result<bool>>;