using System;
using System.Collections.Generic;
namespace DemirhanGroup.Data.Entities;

public class Order : BaseEntity
{
    public string OrderNumber { get; set; } = string.Empty; // DG-2025-0001
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    // Müşteri
    public int CustomerId { get; set; }
    public User Customer { get; set; } = null!;

    // Tutar bilgileri
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }

    // Durum
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime? ShippedDate { get; set; }
    public DateTime? DeliveredDate { get; set; }

    // Teslimat
    public string ShippingAddress { get; set; } = string.Empty;
    public string? ShippingNote { get; set; }

    // Logo entegrasyonu
    public string? LogoOrderId { get; set; }

    // İlişkiler
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public Invoice? Invoice { get; set; }
}

public enum OrderStatus
{
    Pending = 1,        // Beklemede
    Confirmed = 2,      // Onaylandı
    Processing = 3,     // İşleniyor
    Shipped = 4,        // Kargoya verildi
    Delivered = 5,      // Teslim edildi
    Cancelled = 6,      // İptal edildi
    Returned = 7        // İade edildi
}