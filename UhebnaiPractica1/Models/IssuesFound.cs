using System;
using System.Collections.Generic;

namespace UhebnaiPractica1.Models;

public partial class IssuesFound
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;

    public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
}
