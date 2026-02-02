using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Interfaces.Repositories;
public interface IProductRepository
{
    Task<Product> GetByIdAsync(Guid id);
    Task<IEnumerable<Product>> GetAllAsync();
}