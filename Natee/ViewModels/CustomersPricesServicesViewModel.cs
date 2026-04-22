using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Natee.ViewModels
{
    internal class CustomersPricesServicesViewModel
    {
        public int CustomersID { get; set; }
        public decimal CustomerPreviousDebt { get; set; }
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public decimal ServicePrice { get; set; }


    }
}
