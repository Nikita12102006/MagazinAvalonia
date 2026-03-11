using System;
using System.Collections.Generic;

namespace UhebnaiPractica1.Models;

public partial class User
{
    public string UsersId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public int? IsManager { get; set; }

    public int? IsEngineer { get; set; }

    public string? Phone { get; set; }

    public int? IsOperator { get; set; }

    public int? RoleId { get; set; }

    public string? Image { get; set; }

    public string? Password { get; set; }

    public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();

    public virtual Role? Role { get; set; }

    public virtual ICollection<VendingMachine> VendingMachineEngineers { get; set; } = new List<VendingMachine>();

    public virtual ICollection<VendingMachine> VendingMachineManagers { get; set; } = new List<VendingMachine>();

    public virtual ICollection<VendingMachine> VendingMachineTechnicians { get; set; } = new List<VendingMachine>();

    public virtual ICollection<VendingMachine> VendingMachineUsers { get; set; } = new List<VendingMachine>();
}
