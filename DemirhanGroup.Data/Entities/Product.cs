using System;
using System.Collections.Generic;

namespace DemirhanGroup.Data.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Sku { get; set; } // Stok Kodu
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int StockQuantity { get; set; }
    public int MinOrderQuantity { get; set; } = 1; // Toptan için min. sipariş

    // Logo entegrasyonu için
    public string? LogoProductCode { get; set; }
    public DateTime? LastSyncDate { get; set; }

    // Resimler (JSON array olarak)
    public string? ImageUrls { get; set; } // ["url1", "url2", "url3"]

    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; } = false;

    // İlişkiler
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    
    public int? SellerId { get; set; }
    public Seller? Seller { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}