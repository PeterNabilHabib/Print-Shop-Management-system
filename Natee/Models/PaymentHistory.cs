using System;
using System.Collections.Generic;

namespace Natee.Models;

public partial class PaymentHistory
{
    public int PaymentId { get; set; }

    public int? InvoiceId { get; set; }

    public decimal? AmountPaid { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? PaymentMethod { get; set; }

    public virtual Invoice? Invoice { get; set; }
}
