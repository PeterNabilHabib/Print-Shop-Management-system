using System;
using System.Collections.Generic;

namespace Natee.Models;

public partial class Invoice
{
    public int InvoiceId { get; set; }

    public int OrderId { get; set; }

    public decimal? PreviousDebt { get; set; }

    public decimal CurrentAmount { get; set; }

    public decimal? FinalTotal { get; set; }

    public decimal? PaidAmount { get; set; }

    public string? PaymentStatus { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual ICollection<PaymentHistory> PaymentHistories { get; set; } = new List<PaymentHistory>();
}
