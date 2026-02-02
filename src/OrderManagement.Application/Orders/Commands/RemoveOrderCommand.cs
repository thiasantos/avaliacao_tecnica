using MediatR;
using OrderManagement.Application.Common;

namespace OrderManagement.Application.Orders.Commands;
public record RemoveOrderCommand(Guid Id) : IRequest<Result<bool>>;