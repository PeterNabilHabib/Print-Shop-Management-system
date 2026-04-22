using System;
using System.Collections.Generic;

namespace Natee.Models;

public partial class CustomerPrice
{
    public int CustomerId { get; set; }

    public int ServiceId { get; set; }

    public decimal CustomPrice { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
