namespace BookStoreAPI.Application.DTOs;
using System.ComponentModel.DataAnnotations;

public record BookResponse(int Id, string Title, decimal Price, int Stock, int? CategoryId, string? CategoryName, int? AuthorId, string? AuthorName);
public record CreateBookRequest([Required] string Title, [Range(0.01, double.MaxValue)] decimal Price, [Range(0, int.MaxValue)] int Stock, int? CategoryId, int? AuthorId);
public record UpdateBookRequest([Required] string Title, [Range(0.01, double.MaxValue)] decimal Price, [Range(0, int.MaxValue)] int Stock, int? CategoryId, int? AuthorId);
