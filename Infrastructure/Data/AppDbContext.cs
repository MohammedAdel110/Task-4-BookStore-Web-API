namespace BookStoreAPI.Infrastructure.Data;

using BookStoreAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Author> Authors { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<User>(e => 
        {
            e.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Book>(e =>
        {
            e.Property(p => p.Price).HasColumnType("decimal(18,2)");
            e.ToTable(t => 
            {
                t.HasCheckConstraint("CK_Book_Price", "Price > 0");
                t.HasCheckConstraint("CK_Book_Stock", "Stock >= 0");
            });

            e.HasOne(b => b.Author).WithMany(a => a.Books).HasForeignKey(b => b.AuthorId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(b => b.Category).WithMany(c => c.Books).HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.Property(p => p.TotalAmount).HasColumnType("decimal(18,2)");
            e.HasOne(o => o.User).WithMany(u => u.Orders).HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.Property(p => p.PriceAtPurchase).HasColumnType("decimal(18,2)");
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_OrderItem_Quantity", "Quantity > 0");
                t.HasCheckConstraint("CK_OrderItem_Price", "PriceAtPurchase > 0");
            });

            e.HasOne(oi => oi.Order).WithMany(o => o.Items).HasForeignKey(oi => oi.OrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(oi => oi.Book).WithMany(b => b.OrderItems).HasForeignKey(oi => oi.BookId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
