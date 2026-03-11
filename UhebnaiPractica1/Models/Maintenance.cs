using System;
using System.Collections.Generic;

namespace UhebnaiPractica1.Models;

public partial class Maintenance
{
    public int MaintenanceId { get; set; }

    public DateOnly MaintenanceDate { get; set; }

    public string? VendingMachineId { get; set; }

    public int? IssuesFoundId { get; set; }

    public string? UserId { get; set; }

    public string? WorkDescription { get; set; }

    public virtual IssuesFound? IssuesFound { get; set; }

    public virtual User? User { get; set; }

    public virtual VendingMachine? VendingMachine { get; set; }
}
