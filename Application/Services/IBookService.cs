namespace BookStoreAPI.Application.Services;
using BookStoreAPI.Application.DTOs;

public interface IBookService
{
    Task<List<BookResponse>> GetBooksAsync(string? category, string? author, decimal? minPrice, decimal? maxPrice, string? search, int page = 1, int pageSize = 10);
    Task<BookResponse> GetBookByIdAsync(int id);
    Task<BookResponse> CreateBookAsync(CreateBookRequest request);
    Task<BookResponse> UpdateBookAsync(int id, UpdateBookRequest request);
    Task DeleteBookAsync(int id);
}
