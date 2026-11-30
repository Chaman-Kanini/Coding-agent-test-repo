using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<global::ECommercePlatform.Api.Entities.Product> Products => Set<global::ECommercePlatform.Api.Entities.Product>();
    public DbSet<global::ECommercePlatform.Api.Entities.Customer> Customers => Set<global::ECommercePlatform.Api.Entities.Customer>();
    public DbSet<global::ECommercePlatform.Api.Entities.Order> Orders => Set<global::ECommercePlatform.Api.Entities.Order>();
    public DbSet<global::ECommercePlatform.Api.Entities.OrderItem> OrderItems => Set<global::ECommercePlatform.Api.Entities.OrderItem>();
    public DbSet<global::ECommercePlatform.Api.Entities.Cart> Carts => Set<global::ECommercePlatform.Api.Entities.Cart>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<global::ECommercePlatform.Api.Entities.Product>().ToTable("products");
        modelBuilder.Entity<global::ECommercePlatform.Api.Entities.Customer>().ToTable("customers");
        modelBuilder.Entity<global::ECommercePlatform.Api.Entities.Order>().ToTable("orders");
        modelBuilder.Entity<global::ECommercePlatform.Api.Entities.OrderItem>().ToTable("order_items");
        modelBuilder.Entity<global::ECommercePlatform.Api.Entities.Cart>().ToTable("carts");
    }
}
