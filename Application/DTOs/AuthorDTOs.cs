namespace BookStoreAPI.Application.DTOs;
using System.ComponentModel.DataAnnotations;

public record AuthorResponse(int Id, string Name);
public record CreateAuthorRequest([Required] string Name);
