using System;
using System.Collections.Generic;

namespace UhebnaiPractica1.Models;

public partial class VendingMachine
{
    public string VendingMachinesId { get; set; } = null!;

    public string? SerialNumber { get; set; }

    public string Name { get; set; } = null!;

    public string? UserId { get; set; }

    public string RfidCashCollection { get; set; } = null!;

    public string? Notes { get; set; }

    public string Location { get; set; } = null!;

    public int? WorkModeId { get; set; }

    public string RfidLoading { get; set; } = null!;

    public int? ModelId { get; set; }

    public string KitOnlineId { get; set; } = null!;

    public int? CompanyId { get; set; }

    public int? CriticalThresholdTemplateId { get; set; }

    public int? ServicePriorityId { get; set; }

    public string? ManagerId { get; set; }

    public int? StatusId { get; set; }

    public int? NotificationTemplateId { get; set; }

    public string WorkingHours { get; set; } = null!;

    public string? EngineerId { get; set; }

    public DateOnly InstallDate { get; set; }

    public int? PlaceId { get; set; }

    public int? OperatorsId { get; set; }

    public string? TechnicianId { get; set; }

    public DateOnly LastMaintenanceDate { get; set; }

    public string RfidService { get; set; } = null!;

    public string Coordinates { get; set; } = null!;

    public decimal TotalIncome { get; set; }

    public int? TimezoneId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual CriticalThresholdTemplate? CriticalThresholdTemplate { get; set; }

    public virtual User? Engineer { get; set; }

    public virtual ICollection<MachinePaymentType> MachinePaymentTypes { get; set; } = new List<MachinePaymentType>();

    public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();

    public virtual User? Manager { get; set; }

    public virtual Model? Model { get; set; }

    public virtual NotificationTemplate? NotificationTemplate { get; set; }

    public virtual Operator? Operators { get; set; }

    public virtual Place? Place { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual ServicePriority? ServicePriority { get; set; }

    public virtual Status? Status { get; set; }

    public virtual User? Technician { get; set; }

    public virtual Timezone? Timezone { get; set; }

    public virtual User? User { get; set; }

    public virtual WorkMode? WorkMode { get; set; }
}
