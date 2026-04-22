using Natee.Models;
using System;
using System.Linq;

namespace Natee.Services
{
    internal class DebtPaymentService
    {
        /// <summary>
        /// نتيجة عملية تسديد الدين
        /// </summary>
        public class DebtPaymentResult
        {
            public bool Success { get; set; }
            public string? ErrorMessage { get; set; }
            public decimal DebtBefore { get; set; }
            public decimal DebtAfter { get; set; }
            public decimal AmountPaid { get; set; }
            public string CustomerName { get; set; } = "";
            public DateTime PaymentDate { get; set; }
        }

        /// <summary>
        /// تسديد دين العميل بدون شراء جديد
        /// </summary>
        public static DebtPaymentResult PayCustomerDebt(int customerId, decimal amountPaid)
        {
            if (amountPaid <= 0)
                return new DebtPaymentResult { Success = false, ErrorMessage = "المبلغ يجب أن يكون أكبر من صفر." };

            using (var context = new NateeDbContext())
            {
                // جلب اسم العميل
                var customer = context.Customers.FirstOrDefault(c => c.CustomerId == customerId);
                if (customer == null)
                    return new DebtPaymentResult { Success = false, ErrorMessage = "العميل غير موجود." };

                // ✅ حساب الدين من CurrentAmount فقط — نفس منطق PreviousDebtService
                // عشان نتجنب احتساب PreviousDebt مرتين من FinalTotal
                var orderIds = context.Orders
                    .Where(o => o.CustomerId == customerId)
                    .Select(o => o.OrderId)
                    .ToList();

                var unpaidInvoices = context.Invoices
                    .Where(i => orderIds.Contains(i.OrderId) && (i.CurrentAmount - (i.PaidAmount ?? 0)) > 0)
                    .OrderBy(i => i.InvoiceId)
                    .ToList();

                decimal totalDebt = unpaidInvoices.Sum(i => i.CurrentAmount - (i.PaidAmount ?? 0));

                if (totalDebt <= 0)
                    return new DebtPaymentResult { Success = false, ErrorMessage = "لا يوجد دين مستحق على هذا العميل." };

                // رفض الدفع لو أكبر من الدين
                if (amountPaid > totalDebt)
                    return new DebtPaymentResult
                    {
                        Success = false,
                        ErrorMessage = $"المبلغ المدخل ({amountPaid:N2}) أكبر من إجمالي الدين ({totalDebt:N2}).\nيرجى إدخال مبلغ لا يتجاوز الدين المتبقي."
                    };

                decimal debtBefore = totalDebt;
                decimal remaining = amountPaid;
                var paymentDate = DateTime.Now;

                using (var transaction = context.Database.BeginTransaction())
                {
                    try
                    {
                        // توزيع المبلغ على الفواتير بالترتيب (الأقدم أولاً)
                        foreach (var inv in unpaidInvoices)
                        {
                            if (remaining <= 0) break;

                            decimal due = inv.CurrentAmount - (inv.PaidAmount ?? 0);
                            if (due <= 0) continue;

                            decimal apply = Math.Min(remaining, due);
                            inv.PaidAmount = (inv.PaidAmount ?? 0) + apply;
                            remaining -= apply;

                            // تحديث حالة الفاتورة
                            if (inv.PaidAmount >= inv.CurrentAmount)
                            {
                                inv.PaidAmount = inv.CurrentAmount;
                                inv.PaymentStatus = "Fully Paid";
                            }
                            else if (inv.PaidAmount > 0)
                            {
                                inv.PaymentStatus = "Partially Paid";
                            }

                            context.Invoices.Update(inv);
                        }

                        // سجل دفعة واحدة في PaymentHistory على أول فاتورة غير مسددة
                        var firstInvoice = unpaidInvoices.FirstOrDefault();
                        if (firstInvoice != null)
                        {
                            context.PaymentHistories.Add(new PaymentHistory
                            {
                                InvoiceId = firstInvoice.InvoiceId,
                                AmountPaid = amountPaid,
                                PaymentDate = paymentDate,
                                PaymentMethod = "debt_payment"
                            });
                        }

                        context.SaveChanges();
                        transaction.Commit();

                        // ✅ التعديل: حساب DebtAfter من الداتابيز فعلاً
                        // بدل الحساب الرياضي اللي كان ممكن يكون غلط
                        decimal debtAfter = PreviousDebtService.LoadCustomerPreviousDebt(customerId);

                        return new DebtPaymentResult
                        {
                            Success = true,
                            CustomerName = customer.Name,
                            AmountPaid = amountPaid,
                            DebtBefore = debtBefore,
                            DebtAfter = debtAfter,
                            PaymentDate = paymentDate
                        };
                    }
                    catch (Exception ex)
                    {
                        try { transaction.Rollback(); } catch { }
                        return new DebtPaymentResult { Success = false, ErrorMessage = "حدث خطأ أثناء الحفظ: " + ex.Message };
                    }
                }
            }
        }
    }
}