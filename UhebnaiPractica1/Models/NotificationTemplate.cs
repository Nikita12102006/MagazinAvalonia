using System;
using System.Collections.Generic;

namespace UhebnaiPractica1.Models;

public partial class NotificationTemplate
{
    public int NotificationTemplateId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}
