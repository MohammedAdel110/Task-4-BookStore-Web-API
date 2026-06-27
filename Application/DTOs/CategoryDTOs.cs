namespace BookStoreAPI.Application.DTOs;
using System.ComponentModel.DataAnnotations;

public record CategoryResponse(int Id, string Name);
public record CreateCategoryRequest([Required] string Name);
