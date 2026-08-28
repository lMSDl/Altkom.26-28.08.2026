using System;
using System.Collections.Generic;

namespace DAL.DatabaseFirst.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string? ProductName { get; set; }

    public decimal Price { get; set; }

    public string Description { get; set; } = null!;

    public int? OrderId { get; set; }

    public string? ProductInfo { get; set; }

    public virtual Order? Order { get; set; }
}
