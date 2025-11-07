namespace DemirhanGroup.Core.DTOs.Product;

public class ProductListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Sku { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int StockQuantity { get; set; }
    public int MinOrderQuantity { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? SellerName { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public string? ImageUrls { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ProductDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Sku { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int StockQuantity { get; set; }
    public int MinOrderQuantity { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int? SellerId { get; set; }
    public string? SellerName { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public string? ImageUrls { get; set; }
    public string? LogoProductCode { get; set; }
    public DateTime? LastSyncDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Sku { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int StockQuantity { get; set; }
    public int MinOrderQuantity { get; set; } = 1;
    public int CategoryId { get; set; }
    public int? SellerId { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; } = false;
    public string? ImageUrls { get; set; }
}

public class UpdateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Sku { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int StockQuantity { get; set; }
    public int MinOrderQuantity { get; set; }
    public int CategoryId { get; set; }
    public int? SellerId { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public string? ImageUrls { get; set; }
}
