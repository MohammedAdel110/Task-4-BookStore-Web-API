namespace BookStoreAPI.Application.DTOs;
using System.ComponentModel.DataAnnotations;

public record RegisterRequest([Required] string Name, [Required, EmailAddress] string Email, [Required, MinLength(6)] string Password);
public record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);
public record AuthResponse(string Token, string Role, string Name);
