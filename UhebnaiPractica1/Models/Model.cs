using System;
using System.Collections.Generic;

namespace UhebnaiPractica1.Models;

public partial class Model
{
    public int ModelId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}
