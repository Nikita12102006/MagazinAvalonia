using System;
using System.Collections.Generic;

namespace UhebnaiPractica1.Models;

public partial class MachinePaymentType
{
    public int MachinePaymentTypeId { get; set; }

    public string? VendingMachineId { get; set; }

    public int? PaymentTypeId { get; set; }

    public virtual PaymentType? PaymentType { get; set; }

    public virtual VendingMachine? VendingMachine { get; set; }
}
