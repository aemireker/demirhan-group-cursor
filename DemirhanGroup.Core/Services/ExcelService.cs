using DemirhanGroup.Data.Context;
using DemirhanGroup.Data.Entities;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Globalization;

namespace DemirhanGroup.Core.Services;

public class ExcelService
{
    private readonly ApplicationDbContext _context;

    public ExcelService(ApplicationDbContext context)
    {
        _context = context;
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Ücretsiz kullanım için
    }

    public async Task<byte[]> ExportProductsToExcel()
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .Where(p => p.IsActive)
            .OrderBy(p => p.Category.Name)
            .ThenBy(p => p.Name)
            .ToListAsync();

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Ürünler");

        // Başlıklar
        worksheet.Cells[1, 1].Value = "Stok Kodu";
        worksheet.Cells[1, 2].Value = "Ürün Adı";
        worksheet.Cells[1, 3].Value = "Açıklama";
        worksheet.Cells[1, 4].Value = "Kategori";
        worksheet.Cells[1, 5].Value = "Satıcı";
        worksheet.Cells[1, 6].Value = "Fiyat";
        worksheet.Cells[1, 7].Value = "İndirimli Fiyat";
        worksheet.Cells[1, 8].Value = "Stok Miktarı";
        worksheet.Cells[1, 9].Value = "Min. Sipariş";
        worksheet.Cells[1, 10].Value = "Logo Ürün Kodu";
        worksheet.Cells[1, 11].Value = "Son Senkronizasyon";

        // Veriler
        for (int i = 0; i < products.Count; i++)
        {
            var product = products[i];
            var row = i + 2;

            worksheet.Cells[row, 1].Value = product.Sku;
            worksheet.Cells[row, 2].Value = product.Name;
            worksheet.Cells[row, 3].Value = product.Description;
            worksheet.Cells[row, 4].Value = product.Category.Name;
            worksheet.Cells[row, 5].Value = product.Seller?.CompanyName ?? "";
            worksheet.Cells[row, 6].Value = product.Price;
            worksheet.Cells[row, 7].Value = product.DiscountPrice;
            worksheet.Cells[row, 8].Value = product.StockQuantity;
            worksheet.Cells[row, 9].Value = product.MinOrderQuantity;
            worksheet.Cells[row, 10].Value = product.LogoProductCode;
            worksheet.Cells[row, 11].Value = product.LastSyncDate?.ToString("dd.MM.yyyy HH:mm");
        }

        // Stil
        worksheet.Cells[1, 1, 1, 11].Style.Font.Bold = true;
        worksheet.Cells[1, 1, 1, 11].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
        worksheet.Cells[1, 1, 1, 11].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);

        worksheet.Cells.AutoFitColumns();

        return package.GetAsByteArray();
    }

    public async Task<(bool Success, string Message, int ProcessedCount)> ImportProductsFromExcel(Stream fileStream)
    {
        try
        {
            using var package = new ExcelPackage(fileStream);
            var worksheet = package.Workbook.Worksheets[0];

            if (worksheet == null)
                return (false, "Excel dosyasında veri bulunamadı", 0);

            var processedCount = 0;
            var rowCount = worksheet.Dimension?.Rows ?? 0;

            for (int row = 2; row <= rowCount; row++) // 1. satır başlık
            {
                var sku = worksheet.Cells[row, 1].Value?.ToString();
                var name = worksheet.Cells[row, 2].Value?.ToString();
                var description = worksheet.Cells[row, 3].Value?.ToString();
                var categoryName = worksheet.Cells[row, 4].Value?.ToString();
                var sellerName = worksheet.Cells[row, 5].Value?.ToString();
                var priceStr = worksheet.Cells[row, 6].Value?.ToString();
                var discountPriceStr = worksheet.Cells[row, 7].Value?.ToString();
                var stockStr = worksheet.Cells[row, 8].Value?.ToString();
                var minOrderStr = worksheet.Cells[row, 9].Value?.ToString();
                var logoCode = worksheet.Cells[row, 10].Value?.ToString();

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(sku))
                    continue;

                // Kategoriyi bul veya oluştur
                var category = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Name == categoryName);
                
                if (category == null && !string.IsNullOrEmpty(categoryName))
                {
                    category = new Category
                    {
                        Name = categoryName,
                        Description = "",
                        DisplayOrder = 999,
                        IsActive = true
                    };
                    _context.Categories.Add(category);
                    await _context.SaveChangesAsync();
                }

                // Satıcıyı bul
                Seller? seller = null;
                if (!string.IsNullOrEmpty(sellerName))
                {
                    seller = await _context.Sellers
                        .FirstOrDefaultAsync(s => s.CompanyName == sellerName);
                }

                // Fiyatları parse et
                decimal.TryParse(priceStr, NumberStyles.Currency, CultureInfo.InvariantCulture, out decimal price);
                decimal.TryParse(discountPriceStr, NumberStyles.Currency, CultureInfo.InvariantCulture, out decimal discountPrice);
                int.TryParse(stockStr, out int stock);
                int.TryParse(minOrderStr, out int minOrder);

                if (minOrder == 0) minOrder = 1;

                // Mevcut ürünü bul veya yeni oluştur
                var existingProduct = await _context.Products
                    .FirstOrDefaultAsync(p => p.Sku == sku);

                if (existingProduct != null)
                {
                    // Güncelle
                    existingProduct.Name = name;
                    existingProduct.Description = description ?? "";
                    existingProduct.Price = price;
                    existingProduct.DiscountPrice = discountPrice > 0 ? discountPrice : null;
                    existingProduct.StockQuantity = stock;
                    existingProduct.MinOrderQuantity = minOrder;
                    existingProduct.LogoProductCode = logoCode;
                    existingProduct.LastSyncDate = DateTime.UtcNow;
                    existingProduct.UpdatedAt = DateTime.UtcNow;

                    if (category != null)
                        existingProduct.CategoryId = category.Id;
                    
                    if (seller != null)
                        existingProduct.SellerId = seller.Id;
                }
                else
                {
                    // Yeni ürün oluştur
                    var newProduct = new Product
                    {
                        Name = name,
                        Description = description ?? "",
                        Sku = sku,
                        Price = price,
                        DiscountPrice = discountPrice > 0 ? discountPrice : null,
                        StockQuantity = stock,
                        MinOrderQuantity = minOrder,
                        LogoProductCode = logoCode,
                        LastSyncDate = DateTime.UtcNow,
                        CategoryId = category?.Id ?? 1, // Varsayılan kategori
                        SellerId = seller?.Id,
                        IsActive = true,
                        IsFeatured = false
                    };

                    _context.Products.Add(newProduct);
                }

                processedCount++;
            }

            await _context.SaveChangesAsync();
            return (true, $"{processedCount} ürün başarıyla işlendi", processedCount);
        }
        catch (Exception ex)
        {
            return (false, $"Excel import hatası: {ex.Message}", 0);
        }
    }

    public async Task<byte[]> ExportOrdersToExcel(DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(o => o.OrderDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(o => o.OrderDate <= endDate.Value);

        var orders = await query
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Siparişler");

        // Başlıklar
        worksheet.Cells[1, 1].Value = "Sipariş No";
        worksheet.Cells[1, 2].Value = "Müşteri";
        worksheet.Cells[1, 3].Value = "Email";
        worksheet.Cells[1, 4].Value = "Telefon";
        worksheet.Cells[1, 5].Value = "Sipariş Tarihi";
        worksheet.Cells[1, 6].Value = "Durum";
        worksheet.Cells[1, 7].Value = "Ara Toplam";
        worksheet.Cells[1, 8].Value = "KDV";
        worksheet.Cells[1, 9].Value = "Toplam";
        worksheet.Cells[1, 10].Value = "Ürün Sayısı";

        // Veriler
        for (int i = 0; i < orders.Count; i++)
        {
            var order = orders[i];
            var row = i + 2;

            worksheet.Cells[row, 1].Value = order.OrderNumber;
            worksheet.Cells[row, 2].Value = order.Customer.FirstName + " " + order.Customer.LastName;
            worksheet.Cells[row, 3].Value = order.Customer.Email;
            worksheet.Cells[row, 4].Value = order.Customer.Phone;
            worksheet.Cells[row, 5].Value = order.OrderDate.ToString("dd.MM.yyyy HH:mm");
            worksheet.Cells[row, 6].Value = GetOrderStatusText(order.Status);
            worksheet.Cells[row, 7].Value = order.SubTotal;
            worksheet.Cells[row, 8].Value = order.TaxAmount;
            worksheet.Cells[row, 9].Value = order.TotalAmount;
            worksheet.Cells[row, 10].Value = order.OrderItems.Count;
        }

        // Stil
        worksheet.Cells[1, 1, 1, 10].Style.Font.Bold = true;
        worksheet.Cells[1, 1, 1, 10].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
        worksheet.Cells[1, 1, 1, 10].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen);

        worksheet.Cells.AutoFitColumns();

        return package.GetAsByteArray();
    }

    private string GetOrderStatusText(OrderStatus status)
    {
        return status switch
        {
            OrderStatus.Pending => "Beklemede",
            OrderStatus.Confirmed => "Onaylandı",
            OrderStatus.Processing => "İşleniyor",
            OrderStatus.Shipped => "Kargoya Verildi",
            OrderStatus.Delivered => "Teslim Edildi",
            OrderStatus.Cancelled => "İptal Edildi",
            OrderStatus.Returned => "İade Edildi",
            _ => "Bilinmiyor"
        };
    }
}
