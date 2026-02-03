using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces.Repositories;
using OrderManagement.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Infrastructure.Repositories;
public class CustomerRepository : ICustomerRepository
{
    private readonly ApplicationDbContext _context;
    public CustomerRepository(ApplicationDbContext context) => _context = context;

    public async Task<Customer> GetByIdAsync(Guid id)
        => await _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
}