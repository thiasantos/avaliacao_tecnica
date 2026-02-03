using OrderManagement.Domain.Entities.Base;
using OrderManagement.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Domain.Entities;
public class Order : Entity
{
    public DateTime OrderDate { get; private set; } = DateTime.UtcNow;
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }

    [Timestamp]
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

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
        if (quantity <= 0) throw new ArgumentException("A quantidade deve ser maior que zero.");

        var existingItem = _items.FirstOrDefault(x => x.ProductId == product.Id);

        if (existingItem != null)
        {
            existingItem.AddQuantity(quantity);
        }
        else
        {
            var item = new OrderItem(Id, product.Id, product.Name, quantity, product.Price);
            _items.Add(item);
        }
        
        CalculateTotal();
    }

    public void UpdateOrderData(OrderStatus newStatus, List<(Product product, int quantity)> newItems)
    {
        this.Status = newStatus;

        var newItemsByProductId = newItems.ToDictionary(x => x.product.Id);

        _items.RemoveAll(x => !newItemsByProductId.ContainsKey(x.ProductId));

        foreach (var (product, quantity) in newItems)
        {
            var existingItem = _items.FirstOrDefault(x => x.ProductId == product.Id);
            if (existingItem == null)
            {
                var item = new OrderItem(Id, product.Id, product.Name, quantity, product.Price);
                _items.Add(item);
                continue;
            }

            if (existingItem.Quantity != quantity)
            {
                _items.Remove(existingItem);
                _items.Add(new OrderItem(Id, product.Id, product.Name, quantity, product.Price));
            }
        }

        CalculateTotal();
    }

    private void CalculateTotal()
        => TotalAmount = _items.Sum(x => x.TotalPrice);

    public void UpdateStatus(OrderStatus newStatus)
    {
        Status = newStatus;
    }

    public void SetRowVersion(byte[] rowVersion)
    {
        RowVersion = rowVersion;
    }
}