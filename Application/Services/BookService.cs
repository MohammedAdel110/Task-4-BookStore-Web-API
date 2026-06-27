namespace BookStoreAPI.Application.Services;
using BookStoreAPI.Application.DTOs;
using BookStoreAPI.Domain.Entities;
using BookStoreAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class BookService : IBookService
{
    private readonly AppDbContext _context;

    public BookService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<BookResponse>> GetBooksAsync(string? category, string? author, decimal? minPrice, decimal? maxPrice, string? search, int page = 1, int pageSize = 10)
    {
        var query = _context.Books
            .Include(b => b.Category)
            .Include(b => b.Author)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrEmpty(category))
            query = query.Where(b => b.Category!.Name.Contains(category));
            
        if (!string.IsNullOrEmpty(author))
            query = query.Where(b => b.Author!.Name.Contains(author));

        if (minPrice.HasValue)
            query = query.Where(b => b.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(b => b.Price <= maxPrice.Value);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(b => b.Title.Contains(search));

        var books = await query
            .OrderBy(b => b.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return books.Select(b => new BookResponse(b.Id, b.Title, b.Price, b.Stock, b.CategoryId, b.Category?.Name, b.AuthorId, b.Author?.Name)).ToList();
    }

    public async Task<BookResponse> GetBookByIdAsync(int id)
    {
        var b = await _context.Books
            .Include(b => b.Category)
            .Include(b => b.Author)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (b == null) throw new KeyNotFoundException("Book not found.");

        return new BookResponse(b.Id, b.Title, b.Price, b.Stock, b.CategoryId, b.Category?.Name, b.AuthorId, b.Author?.Name);
    }

    public async Task<BookResponse> CreateBookAsync(CreateBookRequest request)
    {
        var book = new Book
        {
            Title = request.Title,
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = request.CategoryId,
            AuthorId = request.AuthorId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return await GetBookByIdAsync(book.Id);
    }

    public async Task<BookResponse> UpdateBookAsync(int id, UpdateBookRequest request)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) throw new KeyNotFoundException("Book not found.");

        book.Title = request.Title;
        book.Price = request.Price;
        book.Stock = request.Stock;
        book.CategoryId = request.CategoryId;
        book.AuthorId = request.AuthorId;

        await _context.SaveChangesAsync();
        return await GetBookByIdAsync(book.Id);
    }

    public async Task DeleteBookAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) throw new KeyNotFoundException("Book not found.");

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
    }
}
