using EcommerceBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceBlazor.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Monetary precision
        modelBuilder.Entity<Product>()
            .Property(p => p.SellingPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Product>()
            .Property(p => p.CostPrice)
            .HasPrecision(18, 2);

        // Seed default Admin account
        modelBuilder.Entity<Admin>().HasData(
            new Admin
            {
                Id = 1,
                Username = "admin",
                Password = "admin123"
            }
        );

        // Seed initial sample products for catalog
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Laptop Dell XPS 15",
                CategoryId = 1,
                SupplierId = 1,
                Unit = "Chiếc",
                SellingPrice = 1899.99m,
                CostPrice = 1500.00m,
                StockQuantity = 15,
                Status = true,
                CreatedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 2,
                Name = "Apple iPhone 16 Pro",
                CategoryId = 2,
                SupplierId = 2,
                Unit = "Chiếc",
                SellingPrice = 1199.00m,
                CostPrice = 950.00m,
                StockQuantity = 28,
                Status = true,
                CreatedDate = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 3,
                Name = "Bàn phím cơ không dây Keychron K2",
                CategoryId = 3,
                SupplierId = 3,
                Unit = "Hộp",
                SellingPrice = 89.00m,
                CostPrice = 60.00m,
                StockQuantity = 45,
                Status = true,
                CreatedDate = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 4,
                Name = "Tai nghe chống ồn Sony WH-1000XM5",
                CategoryId = 3,
                SupplierId = 1,
                Unit = "Chiếc",
                SellingPrice = 349.99m,
                CostPrice = 280.00m,
                StockQuantity = 8,
                Status = true,
                CreatedDate = new DateTime(2026, 1, 4, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
