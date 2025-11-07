using System;
namespace DemirhanGroup.Data.Entities;

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string ProductName { get; set; } = string.Empty; // Snapshot (ürün silinirse)
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TaxRate { get; set; } = 0.20m; // %20 KDV
    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }
}