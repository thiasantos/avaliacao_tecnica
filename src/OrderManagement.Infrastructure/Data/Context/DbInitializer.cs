using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Data.Context;
public static class DbInitializer
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        var customerId = Guid.Parse("D1A2B3C4-E5F6-7890-ABCD-EF1234567890");

        modelBuilder.Entity<Customer>().HasData(
            new Customer("Cliente Global", "cliente@gmail.com", "11999999999") { }
        );

        modelBuilder.Entity<Product>().HasData(
            new { Id = Guid.NewGuid(), Name = "Produto Premium", Price = 5300.00m },
            new { Id = Guid.NewGuid(), Name = "Produto Standard", Price = 2000.00m },
            new { Id = Guid.NewGuid(), Name = "Produto Econômico", Price = 800.00m }
        );
    }
}