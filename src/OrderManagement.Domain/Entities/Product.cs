using OrderManagement.Domain.Entities.Base;
#nullable disable
namespace OrderManagement.Domain.Entities;
public class Product : Entity
{
    public string Name { get; private set; }
    public decimal Price { get; private set; }

    private Product() { }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}