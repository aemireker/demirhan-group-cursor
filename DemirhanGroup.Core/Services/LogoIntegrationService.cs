using System.Data;
using Microsoft.Data.SqlClient;
using DemirhanGroup.Data.Context;
using DemirhanGroup.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DemirhanGroup.Core.Services;

public class LogoIntegrationService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LogoIntegrationService> _logger;

    public LogoIntegrationService(
        ApplicationDbContext context, 
        IConfiguration configuration,
        ILogger<LogoIntegrationService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<bool> SyncProductsFromLogo()
    {
        var integration = await _context.LogoIntegrations
            .FirstOrDefaultAsync(x => x.IsActive);

        if (integration == null)
        {
            _logger.LogWarning("Aktif Logo entegrasyonu bulunamadı");
            return false;
        }

        var syncLog = new LogoSyncLog
        {
            SyncDate = DateTime.UtcNow,
            SyncType = "Products",
            IsSuccess = false,
            RecordsProcessed = 0,
            RecordsUpdated = 0,
            RecordsCreated = 0,
            Duration = TimeSpan.Zero
        };

        var startTime = DateTime.UtcNow;

        try
        {
            // Logo veritabanına bağlan
            var connectionString = $"Server={integration.ApiUrl};Database={integration.DatabaseName};User Id={integration.Username};Password={integration.Password};TrustServerCertificate=true;";
            
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            // Logo'dan ürünleri çek
            var logoProducts = await GetLogoProducts(connection);
            
            syncLog.RecordsProcessed = logoProducts.Count;

            foreach (var logoProduct in logoProducts)
            {
                var existingProduct = await _context.Products
                    .FirstOrDefaultAsync(p => p.LogoProductCode == logoProduct.Code);

                if (existingProduct != null)
                {
                    // Mevcut ürünü güncelle
                    existingProduct.Name = logoProduct.Name;
                    existingProduct.Price = logoProduct.Price;
                    existingProduct.StockQuantity = logoProduct.Stock;
                    existingProduct.LastSyncDate = DateTime.UtcNow;
                    syncLog.RecordsUpdated++;
                }
                else
                {
                    // Yeni ürün oluştur
                    var newProduct = new Product
                    {
                        Name = logoProduct.Name,
                        Description = logoProduct.Description ?? "",
                        Sku = logoProduct.Code,
                        Price = logoProduct.Price,
                        StockQuantity = logoProduct.Stock,
                        LogoProductCode = logoProduct.Code,
                        LastSyncDate = DateTime.UtcNow,
                        CategoryId = 1, // Varsayılan kategori
                        IsActive = true,
                        MinOrderQuantity = 1
                    };

                    _context.Products.Add(newProduct);
                    syncLog.RecordsCreated++;
                }
            }

            await _context.SaveChangesAsync();
            
            integration.LastSyncDate = DateTime.UtcNow;
            integration.LastError = null;
            await _context.SaveChangesAsync();

            syncLog.IsSuccess = true;
            syncLog.Duration = DateTime.UtcNow - startTime;
            
            _context.LogoSyncLogs.Add(syncLog);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Logo senkronizasyonu başarılı: {syncLog.RecordsProcessed} ürün işlendi");
            return true;
        }
        catch (Exception ex)
        {
            syncLog.IsSuccess = false;
            syncLog.ErrorMessage = ex.Message;
            syncLog.Duration = DateTime.UtcNow - startTime;
            
            integration.LastError = ex.Message;
            await _context.SaveChangesAsync();

            _context.LogoSyncLogs.Add(syncLog);
            await _context.SaveChangesAsync();

            _logger.LogError(ex, "Logo senkronizasyonu hatası");
            return false;
        }
    }

    private async Task<List<LogoProductDto>> GetLogoProducts(SqlConnection connection)
    {
        var products = new List<LogoProductDto>();
        
        var query = @"
            SELECT 
                STOK_KODU as Code,
                STOK_ADI as Name,
                STOK_ACIKLAMA as Description,
                SATIS_FIYATI as Price,
                STOK_MIKTARI as Stock
            FROM STOKLAR 
            WHERE STOK_DURUMU = 'A' 
            AND STOK_MIKTARI > 0";

        using var command = new SqlCommand(query, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            products.Add(new LogoProductDto
            {
                Code = reader["Code"].ToString() ?? "",
                Name = reader["Name"].ToString() ?? "",
                Description = reader["Description"].ToString(),
                Price = Convert.ToDecimal(reader["Price"]),
                Stock = Convert.ToInt32(reader["Stock"])
            });
        }

        return products;
    }

    public async Task<bool> TestConnection()
    {
        var integration = await _context.LogoIntegrations
            .FirstOrDefaultAsync(x => x.IsActive);

        if (integration == null)
            return false;

        try
        {
            var connectionString = $"Server={integration.ApiUrl};Database={integration.DatabaseName};User Id={integration.Username};Password={integration.Password};TrustServerCertificate=true;";
            
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            
            _logger.LogInformation("Logo veritabanı bağlantısı başarılı");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Logo veritabanı bağlantı hatası");
            return false;
        }
    }
}

public class LogoProductDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
