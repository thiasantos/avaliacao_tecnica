namespace OrderManagement.Application.DTOs;
public record OrderItemInput(Guid ProductId, int Quantity);