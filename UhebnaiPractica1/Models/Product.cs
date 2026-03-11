using System;
using System.Collections.Generic;

namespace UhebnaiPractica1.Models;

public partial class Product
{
    public string ProductId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public int MinStock { get; set; }

    public string? Description { get; set; }

    public string? VendingMachineId { get; set; }

    public int? QuantityAvailable { get; set; }

    public float? SalesTrend { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual VendingMachine? VendingMachine { get; set; }
}
