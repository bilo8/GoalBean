using GoalBean.DAL.Models;
using GoalBean.DAL.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GoalBean.DAL.Data
{
    public class AppDbContext
        : IdentityDbContext<AppUser, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<CafeTable> CafeTables => Set<CafeTable>();
        public DbSet<CafeOrder> CafeOrders => Set<CafeOrder>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Receipt> Receipts => Set<Receipt>();
        public DbSet<Expense> Expenses => Set<Expense>();
        public DbSet<CafeSettings> CafeSettings => Set<CafeSettings>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<AppUser>()
                .Property(u => u.FullName)
                .HasMaxLength(100)
                .IsRequired();

            // Category and Product
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .Property(p => p.PriceUSD)
                .HasPrecision(18, 2);

            // CafeTable
            modelBuilder.Entity<CafeTable>()
                .HasIndex(t => t.TableNumber)
                .IsUnique();

            modelBuilder.Entity<CafeTable>()
                .HasMany(t => t.Orders)
                .WithOne(o => o.CafeTable)
                .HasForeignKey(o => o.CafeTableId)
                .OnDelete(DeleteBehavior.Restrict);

            // CafeOrder
            modelBuilder.Entity<CafeOrder>()
                .HasOne(o => o.CreatedByUser)
                .WithMany()
                .HasForeignKey(o => o.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CafeOrder>()
                .Property(o => o.ExchangeRate)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CafeOrder>()
                .Property(o => o.TotalUSD)
                .HasPrecision(18, 2);

            // Only one open order per table
            modelBuilder.Entity<CafeOrder>()
                .HasIndex(o => o.CafeTableId)
                .IsUnique()
                .HasFilter("[CafeTableId] IS NOT NULL AND [Status] = 1");

            // OrderItem
            modelBuilder.Entity<OrderItem>()
                .HasOne(i => i.CafeOrder)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(i => i.CafeOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .Property(i => i.UnitPriceUSD)
                .HasPrecision(18, 2);

            // Payment
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.CafeOrder)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.CafeOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .Property(p => p.AmountReceived)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.ReceivedByUser)
                .WithMany()
                .HasForeignKey(p => p.ReceivedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(p => p.ReferenceNumber)
                .HasMaxLength(100);

            // Receipt
            modelBuilder.Entity<Receipt>()
                .HasOne(r => r.CafeOrder)
                .WithOne(o => o.Receipt)
                .HasForeignKey<Receipt>(r => r.CafeOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            // Expense
            modelBuilder.Entity<Expense>()
                .Property(e => e.AmountUSD)
                .HasPrecision(18, 2);

            // CafeSettings
            modelBuilder.Entity<CafeSettings>()
                .Property(s => s.ExchangeRate)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(i => i.ProductNameSnapshot)
                .HasMaxLength(100)
                .IsRequired();
        }
    }
}