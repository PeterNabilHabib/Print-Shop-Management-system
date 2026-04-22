using Natee.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Natee.Services
{
    internal class ProfitReportService
    {
        /// <summary>
        /// الحصالة = مجموع المبالغ المقبوضة فعلاً في يوم معين من PaymentHistory
        /// </summary>
        public static decimal GetCashReport(DateTime date)
        {
            using (var context = new NateeDbContext())
            {
                var cash = context.PaymentHistories
                    .Where(ph => ph.PaymentDate.HasValue
                              && ph.PaymentDate.Value.Date == date.Date)
                    .Sum(ph => ph.AmountPaid ?? 0);

                return cash;
            }
        }

        /// <summary>
        /// الحصالة = مجموع المبالغ المقبوضة فعلاً في نطاق تاريخ من PaymentHistory
        /// </summary>
        public static decimal GetCashReportRange(DateTime fromDate, DateTime toDate)
        {
            var from = fromDate.Date;
            var to = toDate.Date;

            using (var context = new NateeDbContext())
            {
                var cash = context.PaymentHistories
                    .Where(ph => ph.PaymentDate.HasValue
                              && ph.PaymentDate.Value.Date >= from
                              && ph.PaymentDate.Value.Date <= to)
                    .Sum(ph => ph.AmountPaid ?? 0);

                return cash;
            }
        }

        /// <summary>
        /// تفصيل يومي للحصالة من PaymentHistory لكل يوم في النطاق
        /// </summary>
        public static List<(DateTime Date, decimal Cash)> GetDailyCashTotals(DateTime fromDate, DateTime toDate)
        {
            var from = fromDate.Date;
            var to = toDate.Date;

            using (var context = new NateeDbContext())
            {
                // تجميع المدفوعات الفعلية حسب تاريخ الدفع
                var grouped = context.PaymentHistories
                    .Where(ph => ph.PaymentDate.HasValue
                              && ph.PaymentDate.Value.Date >= from
                              && ph.PaymentDate.Value.Date <= to)
                    .GroupBy(ph => ph.PaymentDate.Value.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Total = g.Sum(ph => ph.AmountPaid ?? 0)
                    })
                    .ToList();

                var dict = grouped.ToDictionary(x => x.Date, x => x.Total);

                var result = new List<(DateTime Date, decimal Cash)>();
                for (var d = from; d <= to; d = d.AddDays(1))
                {
                    dict.TryGetValue(d, out var total);
                    result.Add((d, total));
                }

                return result;
            }
        }
    }
}