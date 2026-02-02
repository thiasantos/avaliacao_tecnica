using OrderManagement.Domain.Entities.Base;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Entities;
public class Order : Entity
{
    public DateTime OrderDate { get; private set; } = DateTime.UtcNow;
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items;

    private Order() { }

    public Order(Guid customerId)
    {
        CustomerId = customerId;
        Status = OrderStatus.Started;
    }

    public void AddItem(Product product, int quantity)
    {
        var item = new OrderItem(Id, product.Id, product.Name, quantity, product.Price);
        _items.Add(item);
        CalculateTotal();
    }

    private void CalculateTotal()
        => TotalAmount = _items.Sum(x => x.TotalPrice);
}