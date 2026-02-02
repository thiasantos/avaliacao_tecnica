using OrderManagement.Domain.Entities.Base;

#nullable disable
namespace OrderManagement.Domain.Entities;
public class Customer : Entity
{
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }
    private Customer() { }

    public Customer(string name, string email, string phone)
    {
        Name = name;
        Email = email;
        Phone = phone;
    }
}