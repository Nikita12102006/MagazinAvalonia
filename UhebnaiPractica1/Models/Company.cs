using System;
using System.Collections.Generic;
using System.Linq;

namespace UhebnaiPractica1.Models;

public partial class Company
{
    public int CompanyId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();

    // данные из первого автомата компании
    public string? MachineLocation =>
        VendingMachines?.FirstOrDefault()?.Location;

    public string? MachineContact =>
        VendingMachines?.FirstOrDefault()?.UserId;

    public DateOnly? MachineInstallDate =>
        VendingMachines?.FirstOrDefault()?.InstallDate;
}
