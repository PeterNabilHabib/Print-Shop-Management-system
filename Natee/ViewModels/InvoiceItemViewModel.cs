using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Natee.ViewModels
{
    internal class InvoiceItemViewModel
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = null!;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        // خاصية محسوبة لإجمالي السطر
        public decimal Total => UnitPrice * Quantity;
    }
}
