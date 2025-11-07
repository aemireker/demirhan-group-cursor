using System;
using System.Collections.Generic;

namespace DemirhanGroup.Data.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    // İlişkiler
    public ICollection<Product> Products { get; set; } = new List<Product>();
}