using MongoDB.Bson.Serialization.Attributes;

namespace OrderManagement.Application.Orders.DTOs;
[BsonIgnoreExtraElements]
public record OrderDetailResponse(
    [property: BsonId] Guid Id,
    [property: BsonElement("OrderDate")] DateTime OrderDate,
    decimal TotalAmount,
    string Status,
    List<OrderItemDto> Items);