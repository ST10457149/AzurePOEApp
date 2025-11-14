using AzurePOEApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AzurePOEApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Cart> Carts { get; set; } = null!;
        public DbSet<CartItem> CartItems { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<Contract> Contracts { get; set; } = null!;
        public DbSet<ProcessingQueue> ProcessingQueues { get; set; } = null!;
        public DbSet<DatabaseReplica> DatabaseReplicas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contract>()
                .HasOne(c => c.User)
                .WithMany(u => u.Contracts)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProcessingQueue>()
                .HasOne(pq => pq.Order)
                .WithMany()
                .HasForeignKey(pq => pq.OrderId)
                .OnDelete(DeleteBehavior.SetNull);

            // Seed sample data
            SeedData(modelBuilder);

            // Configure decimal precision/scale to avoid SQL Server truncation warnings
            modelBuilder.Entity<Cart>().Property(c => c.TotalPrice).HasPrecision(18, 2);
            modelBuilder.Entity<CartItem>().Property(ci => ci.UnitPrice).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(18, 2);
            modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, SKU = "LAPTOP-001", Name = "Laptop Pro", Description = "High-performance laptop", Price = 1200.00m, Quantity = 50, Category = "Electronics", IsActive = true },
                new Product { Id = 2, SKU = "MOUSE-001", Name = "Wireless Mouse", Description = "Ergonomic wireless mouse", Price = 25.00m, Quantity = 200, Category = "Accessories", IsActive = true },
                new Product { Id = 3, SKU = "KEYBOARD-001", Name = "Mechanical Keyboard", Description = "RGB mechanical keyboard", Price = 80.00m, Quantity = 150, Category = "Accessories", IsActive = true },
                new Product { Id = 4, SKU = "HUB-001", Name = "USB-C Hub", Description = "7-in-1 USB-C hub", Price = 45.00m, Quantity = 100, Category = "Accessories", IsActive = true },
                new Product { Id = 5, SKU = "MONITOR-001", Name = "Monitor 4K", Description = "27-inch 4K monitor", Price = 450.00m, Quantity = 30, Category = "Electronics", IsActive = true }
            );

            // Seed Database Replicas
            modelBuilder.Entity<DatabaseReplica>().HasData(
                new DatabaseReplica { Id = 1, ServerName = "azurepoesqlserver", DatabaseName = "AzurePOEAppDb", Region = "East US", Status = "Active" },
                new DatabaseReplica { Id = 2, ServerName = "azurepoesqlserver-westus", DatabaseName = "AzurePOEAppDb-Replica", Region = "West US", Status = "Active" }
            );
        }
    }
}
