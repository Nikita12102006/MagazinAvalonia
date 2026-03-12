using System;
using System.Collections.Generic;

namespace UhebnaiPractica1.Models;

public partial class Sale
{
    public int SalesId { get; set; }

    public DateTime Timestamps { get; set; }

    public string? ProductId { get; set; }

    public decimal TotalPrice { get; set; }

    public int Quantity { get; set; }

    public int? PaymentMethod { get; set; }

    public string? MachineId { get; set; }

    public virtual VendingMachine? Machine { get; set; }

    public virtual PaymentMethod? PaymentMethodNavigation { get; set; }

    public virtual Product? Product { get; set; }
}
