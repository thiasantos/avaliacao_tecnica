namespace OrderManagement.Application.DTOs;
public record OrderResponse(Guid Id, decimal TotalAmount, string Status);