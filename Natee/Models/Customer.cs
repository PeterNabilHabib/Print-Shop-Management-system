using System;
using System.Collections.Generic;

namespace Natee.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public virtual ICollection<CustomerPrice> CustomerPrices { get; set; } = new List<CustomerPrice>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
