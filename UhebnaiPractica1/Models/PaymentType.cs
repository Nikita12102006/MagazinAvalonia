using System;
using System.Collections.Generic;

namespace UhebnaiPractica1.Models;

public partial class PaymentType
{
    public int PaymentTypeId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<MachinePaymentType> MachinePaymentTypes { get; set; } = new List<MachinePaymentType>();
}
