using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces.Repositories;
using OrderManagement.Infrastructure.Data.Context;

namespace OrderManagement.Infrastructure.Repositories;
public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _context;

    public OrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Order order)
    {
        //order. = null; // Prevent updating navigation property
        var entry = _context.Entry(order);
        if (entry.State == EntityState.Detached)
        {
            _context.Orders.Attach(order);
            entry = _context.Entry(order);

            
        }

        entry.Property(o => o.RowVersion).OriginalValue = order.RowVersion;
        entry.State = EntityState.Modified;

        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Guid id)
    {
        var order = await GetByIdAsync(id);
        if (order != null)
        {
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Order> GetByIdAsync(Guid id)
    {
        return await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);
    }
}