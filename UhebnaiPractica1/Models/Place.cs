using System;
using System.Collections.Generic;

namespace UhebnaiPractica1.Models;

public partial class Place
{
    public int PlaceId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}
