using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Interfaces.Repositories;
public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task UpdateAsync(Order order);
    Task RemoveAsync(Guid id);
    Task<Order> GetByIdAsync(Guid id);
}