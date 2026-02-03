using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Interfaces.Repositories;
public interface ICustomerRepository
{
    Task<Customer> GetByIdAsync(Guid id);
}