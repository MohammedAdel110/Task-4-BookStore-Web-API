namespace BookStoreAPI.Application.Services;
using BookStoreAPI.Application.DTOs;
using BookStoreAPI.Domain.Entities;
using BookStoreAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public interface IAuthorService
{
    Task<List<AuthorResponse>> GetAllAsync();
    Task<AuthorResponse> GetByIdAsync(int id);
    Task<AuthorResponse> CreateAsync(CreateAuthorRequest request);
    Task<AuthorResponse> UpdateAsync(int id, CreateAuthorRequest request);
    Task DeleteAsync(int id);
}

public class AuthorService : IAuthorService
{
    private readonly AppDbContext _context;
    public AuthorService(AppDbContext context) => _context = context;

    public async Task<List<AuthorResponse>> GetAllAsync() => 
        await _context.Authors.AsNoTracking().Select(a => new AuthorResponse(a.Id, a.Name)).ToListAsync();

    public async Task<AuthorResponse> GetByIdAsync(int id)
    {
        var a = await _context.Authors.FindAsync(id);
        if (a == null) throw new KeyNotFoundException("Author not found.");
        return new AuthorResponse(a.Id, a.Name);
    }

    public async Task<AuthorResponse> CreateAsync(CreateAuthorRequest request)
    {
        var author = new Author { Name = request.Name };
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return new AuthorResponse(author.Id, author.Name);
    }

    public async Task<AuthorResponse> UpdateAsync(int id, CreateAuthorRequest request)
    {
        var a = await _context.Authors.FindAsync(id);
        if (a == null) throw new KeyNotFoundException("Author not found.");
        a.Name = request.Name;
        await _context.SaveChangesAsync();
        return new AuthorResponse(a.Id, a.Name);
    }

    public async Task DeleteAsync(int id)
    {
        var a = await _context.Authors.FindAsync(id);
        if (a == null) throw new KeyNotFoundException("Author not found.");
        _context.Authors.Remove(a);
        await _context.SaveChangesAsync();
    }
}
