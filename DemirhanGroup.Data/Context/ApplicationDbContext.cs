using Microsoft.EntityFrameworkCore;
using DemirhanGroup.Data.Entities;
using BCrypt.Net;

namespace DemirhanGroup.Data.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    // DbSet'ler (Tablolar)
    public DbSet<User> Users { get; set; }
    public DbSet<Seller> Sellers { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<LogoIntegration> LogoIntegrations { get; set; }
    public DbSet<LogoSyncLog> LogoSyncLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User tablosu
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.CompanyName).HasMaxLength(200);
            entity.Property(e => e.TaxNumber).HasMaxLength(50);
        });

        // Category tablosu
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        // Seller tablosu
        modelBuilder.Entity<Seller>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CompanyName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.TaxNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CommissionRate).HasColumnType("decimal(5,2)");
            
            // User ilişkisi
            entity.HasOne(e => e.User)
                  .WithOne()
                  .HasForeignKey<Seller>(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Product tablosu
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Sku).HasMaxLength(50);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.DiscountPrice).HasColumnType("decimal(18,2)");
            
            // Category ilişkisi
            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Products)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
            
            // Seller ilişkisi
            entity.HasOne(e => e.Seller)
                  .WithMany(s => s.Products)
                  .HasForeignKey(e => e.SellerId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Order tablosu
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.OrderNumber).IsUnique();
            entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
            
            // Customer ilişkisi
            entity.HasOne(e => e.Customer)
                  .WithMany(u => u.Orders)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // OrderItem tablosu
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TaxRate).HasColumnType("decimal(5,2)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.LineTotal).HasColumnType("decimal(18,2)");
            
            // Order ilişkisi
            entity.HasOne(e => e.Order)
                  .WithMany(o => o.OrderItems)
                  .HasForeignKey(e => e.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
            
            // Product ilişkisi
            entity.HasOne(e => e.Product)
                  .WithMany(p => p.OrderItems)
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Invoice tablosu
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.InvoiceNumber).IsUnique();
            entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
            
            // Order ilişkisi (One-to-One)
            entity.HasOne(e => e.Order)
                  .WithOne(o => o.Invoice)
                  .HasForeignKey<Invoice>(e => e.OrderId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // LogoIntegration tablosu
        modelBuilder.Entity<LogoIntegration>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ApiUrl).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Password).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DatabaseName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastError).HasMaxLength(1000);
        });

        // LogoSyncLog tablosu
        modelBuilder.Entity<LogoSyncLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SyncType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
            entity.Property(e => e.Duration).HasColumnType("time");
        });

        // Seed Data (İlk veriler)
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // SuperAdmin kullanıcısı (Şifre: Admin123!)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Email = "admin@demirhangroup.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                FirstName = "Super",
                LastName = "Admin",
                Phone = "+90 555 000 00 00",
                Role = UserRole.SuperAdmin,
                IsApproved = true,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Örnek kategoriler
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Elektronik", Description = "Elektronik ürünler", DisplayOrder = 1, CreatedAt = DateTime.UtcNow },
            new Category { Id = 2, Name = "Giyim", Description = "Giyim ürünleri", DisplayOrder = 2, CreatedAt = DateTime.UtcNow },
            new Category { Id = 3, Name = "Ev & Yaşam", Description = "Ev ve yaşam ürünleri", DisplayOrder = 3, CreatedAt = DateTime.UtcNow },
            new Category { Id = 4, Name = "Toptan Malzemeler", Description = "Toptan satış malzemeleri", DisplayOrder = 4, CreatedAt = DateTime.UtcNow }
        );

        // Demo ürünler (Logo entegrasyonu öncesi)
        modelBuilder.Entity<Product>().HasData(
            new Product 
            { 
                Id = 1, 
                Name = "Samsung Galaxy S24", 
                Description = "Yeni nesil akıllı telefon", 
                Sku = "SAM-S24-128", 
                Price = 25000, 
                StockQuantity = 50, 
                MinOrderQuantity = 1,
                CategoryId = 1, 
                IsActive = true, 
                IsFeatured = true,
                CreatedAt = DateTime.UtcNow 
            },
            new Product 
            { 
                Id = 2, 
                Name = "iPhone 15 Pro", 
                Description = "Apple'ın en yeni telefonu", 
                Sku = "APP-IP15P-256", 
                Price = 35000, 
                StockQuantity = 30, 
                MinOrderQuantity = 1,
                CategoryId = 1, 
                IsActive = true, 
                IsFeatured = true,
                CreatedAt = DateTime.UtcNow 
            },
            new Product 
            { 
                Id = 3, 
                Name = "Nike Air Max", 
                Description = "Spor ayakkabı", 
                Sku = "NKE-AM-42", 
                Price = 1200, 
                StockQuantity = 100, 
                MinOrderQuantity = 10,
                CategoryId = 2, 
                IsActive = true, 
                IsFeatured = false,
                CreatedAt = DateTime.UtcNow 
            }
        );
    }
}