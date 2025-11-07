using System;
using System.Collections.Generic;
namespace DemirhanGroup.Data.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    // Firma bilgileri (B2B için)
    public string? CompanyName { get; set; }
    public string? TaxNumber { get; set; }
    public string? Address { get; set; }

    // Rol: SuperAdmin, Seller, Customer
    public UserRole Role { get; set; }

    // Müşteri onay durumu
    public bool IsApproved { get; set; } = false;

    // İlişkiler
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public enum UserRole
{
    SuperAdmin = 1,
    Seller = 2,
    Customer = 3
}