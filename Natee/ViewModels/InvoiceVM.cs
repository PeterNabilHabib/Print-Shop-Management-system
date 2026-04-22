using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Natee.ViewModels
{
    internal class InvoiceVM
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal? PreviousDebt { get; set; }
        public decimal currentAmount { get; set; }
        public decimal totalAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public string? PaymentStatus { get; set; }


    }
}
