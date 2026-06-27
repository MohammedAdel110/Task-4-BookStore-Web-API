namespace BookStoreAPI.Application.Services;
using BookStoreAPI.Application.DTOs;
using BookStoreAPI.Domain.Entities;
using BookStoreAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAllAsync();
    Task<CategoryResponse> GetByIdAsync(int id);
    Task<CategoryResponse> CreateAsync(CreateCategoryRequest request);
    Task<CategoryResponse> UpdateAsync(int id, CreateCategoryRequest request);
    Task DeleteAsync(int id);
}

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context) => _context = context;

    public async Task<List<CategoryResponse>> GetAllAsync() => 
        await _context.Categories.AsNoTracking().Select(c => new CategoryResponse(c.Id, c.Name)).ToListAsync();

    public async Task<CategoryResponse> GetByIdAsync(int id)
    {
        var c = await _context.Categories.FindAsync(id);
        if (c == null) throw new KeyNotFoundException("Category not found.");
        return new CategoryResponse(c.Id, c.Name);
    }

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request)
    {
        var cat = new Category { Name = request.Name };
        _context.Categories.Add(cat);
        await _context.SaveChangesAsync();
        return new CategoryResponse(cat.Id, cat.Name);
    }

    public async Task<CategoryResponse> UpdateAsync(int id, CreateCategoryRequest request)
    {
        var c = await _context.Categories.FindAsync(id);
        if (c == null) throw new KeyNotFoundException("Category not found.");
        c.Name = request.Name;
        await _context.SaveChangesAsync();
        return new CategoryResponse(c.Id, c.Name);
    }

    public async Task DeleteAsync(int id)
    {
        var c = await _context.Categories.FindAsync(id);
        if (c == null) throw new KeyNotFoundException("Category not found.");
        _context.Categories.Remove(c);
        await _context.SaveChangesAsync();
    }
}
