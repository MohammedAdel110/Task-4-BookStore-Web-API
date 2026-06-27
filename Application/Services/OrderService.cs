namespace BookStoreAPI.Application.Services;
using BookStoreAPI.Application.DTOs;
using BookStoreAPI.Domain.Entities;
using BookStoreAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public interface IOrderService
{
    Task<OrderResponse> PlaceOrderAsync(int userId, PlaceOrderRequest request);
    Task<List<OrderResponse>> GetUserOrdersAsync(int userId);
    Task<List<OrderResponse>> GetAllOrdersAsync(); 
}

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    public OrderService(AppDbContext context) => _context = context;

    public async Task<OrderResponse> PlaceOrderAsync(int userId, PlaceOrderRequest request)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try 
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) throw new UnauthorizedAccessException("User not found.");

            var order = new Order { UserId = userId };
            decimal totalAmount = 0;

            foreach (var itemReq in request.Items)
            {
                var book = await _context.Books.FindAsync(itemReq.BookId);
                if (book == null) throw new KeyNotFoundException($"Book with ID {itemReq.BookId} not found.");
                if (book.Stock < itemReq.Quantity) throw new InvalidOperationException($"Insufficient stock for book '{book.Title}'.");

                book.Stock -= itemReq.Quantity;
                var orderItem = new OrderItem
                {
                    BookId = book.Id,
                    Quantity = itemReq.Quantity,
                    PriceAtPurchase = book.Price
                };
                
                order.Items.Add(orderItem);
                totalAmount += (orderItem.PriceAtPurchase * orderItem.Quantity);
            }

            order.TotalAmount = totalAmount;
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return await MapOrderResponse(order.Id);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<OrderResponse>> GetUserOrdersAsync(int userId)
    {
        var orderIds = await _context.Orders.Where(o => o.UserId == userId).Select(o => o.Id).ToListAsync();
        var responses = new List<OrderResponse>();
        foreach (var id in orderIds) responses.Add(await MapOrderResponse(id));
        return responses;
    }

    public async Task<List<OrderResponse>> GetAllOrdersAsync()
    {
        var orderIds = await _context.Orders.Select(o => o.Id).ToListAsync();
        var responses = new List<OrderResponse>();
        foreach (var id in orderIds) responses.Add(await MapOrderResponse(id));
        return responses;
    }

    private async Task<OrderResponse> MapOrderResponse(int orderId)
    {
        var o = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
                .ThenInclude(i => i.Book)
            .AsNoTracking()
            .FirstAsync(o => o.Id == orderId);

        var items = o.Items.Select(i => new OrderItemResponse(i.BookId, i.Book?.Title, i.Quantity, i.PriceAtPurchase)).ToList();
        return new OrderResponse(o.Id, o.OrderDate, o.TotalAmount, o.User.Name, items);
    }
}
