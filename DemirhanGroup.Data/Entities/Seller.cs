using System;
using System.Collections.Generic;

namespace DemirhanGroup.Data.Entities;

public class Seller : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    public string CompanyName { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    
    public decimal CommissionRate { get; set; } = 0; // Komisyon oranı
    public bool IsActive { get; set; } = true;
    public bool IsApproved { get; set; } = false;
    
    // Logo entegrasyonu için
    public string? LogoCustomerCode { get; set; }
    public bool UseLogoIntegration { get; set; } = false;
    
    // İlişkiler
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
