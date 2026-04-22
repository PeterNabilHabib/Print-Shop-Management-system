using Natee.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Natee.Services
{
    internal class PreviousDebtService
    {
        public static decimal LoadCustomerPreviousDebt(int customerId)
        {
            using (var context = new NateeDbContext())
            {
                // نحسب الدين من CurrentAmount فقط لتجنب التراكم المضاعف
                // لأن FinalTotal = PreviousDebt + CurrentAmount، وهذا يسبب احتساب نفس الدين مرتين
                var query = from inv in context.Invoices
                            join ord in context.Orders on inv.OrderId equals ord.OrderId
                            where ord.CustomerId == customerId
                            select (inv.CurrentAmount - (inv.PaidAmount ?? 0m));

                decimal totalDebt = query.Any() ? query.Sum() : 0m;

                return Math.Max(0m, totalDebt);
            }
        }
    }
}