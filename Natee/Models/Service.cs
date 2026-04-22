using System;
using System.Collections.Generic;

namespace Natee.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public string ServiceName { get; set; } = null!;

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public int CategoryId { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<CustomerPrice> CustomerPrices { get; set; } = new List<CustomerPrice>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
