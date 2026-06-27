namespace BookStoreAPI.Application.DTOs;
using System.ComponentModel.DataAnnotations;

public record PlaceOrderRequest([Required, MinLength(1)] List<OrderItemRequest> Items);
public record OrderItemRequest(int BookId, [Range(1, int.MaxValue)] int Quantity);

public record OrderResponse(int Id, DateTime OrderDate, decimal TotalAmount, string CustomerName, List<OrderItemResponse> Items);
public record OrderItemResponse(int? BookId, string? BookTitle, int Quantity, decimal PriceAtPurchase);
