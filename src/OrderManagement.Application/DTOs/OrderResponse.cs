using MongoDB.Bson.Serialization.Attributes;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.DTOs;
[BsonIgnoreExtraElements]
public record OrderResponse(Guid Id, decimal TotalAmount, string Status);