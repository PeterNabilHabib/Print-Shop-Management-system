using Natee.Models;
using Natee.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Natee.Services
{
    internal class InvoicesService
    {
        private static string ToDisplayStatus(string dbStatus)
        {
            return dbStatus == "Fully Paid" ? "مدفوع"
                 : dbStatus == "Partially Paid" ? "مدفوع جزئياً"
                 : "غير مدفوع"; // Treat Pending/Not Paid/other as not paid for display
        }

        private static string ToDbStatus(string statusOrDisplay)
        {
            if (string.IsNullOrEmpty(statusOrDisplay)) return "Pending";
            // accept either Arabic or English and normalize to unified DB values
            return statusOrDisplay switch
            {
                "مدفوع" => "Fully Paid",
                "مدفوع جزئياً" => "Partially Paid",
                "غير مدفوع" => "Pending",
                "Fully Paid" => "Fully Paid",
                "Partially Paid" => "Partially Paid",
                "Pending" => "Pending",
                "Not Paid" => "Pending",
                _ => statusOrDisplay
            };
        }

        public static List<InvoiceVM> GetAllInvoices()
        {
            using (var context = new NateeDbContext())
            {
                var invoices = context.Invoices
                    .Select(i => new InvoiceVM
                    {
                        Id = i.InvoiceId,
                        CustomerName = i.Order.Customer.Name,
                        InvoiceDate = i.Order.OrderDate ?? DateTime.MinValue,
                        PreviousDebt = i.CurrentAmount - (i.PaidAmount ?? 0) > 0
                                       ? i.CurrentAmount - (i.PaidAmount ?? 0)
                                       : 0,
                        currentAmount = i.CurrentAmount,
                        totalAmount = i.FinalTotal ?? 0,
                        PaidAmount = i.PaidAmount,
                        PaymentStatus = ToDisplayStatus(i.PaymentStatus ?? "Pending")
                    })
                    .ToList();
                return invoices;
            }
        }

        // keep old misspelled method for compatibility
        public static Invoice GetInvioceById(int Id)
        {
            return GetInvoiceById(Id);
        }

        public static Invoice GetInvoiceById(int Id)
        {
            using (var context = new NateeDbContext())
            {
                var invoice = context.Invoices
                    .FirstOrDefault(i => i.InvoiceId == Id);
                return invoice;
            }
        }

        public static List<InvoiceVM> GetInvoicesByFilters(string? customerName, DateTime? fromDate, DateTime? toDate, string? paymentStatus)
        {
            var invoices = new List<InvoiceVM>();
            using (var context = new NateeDbContext())
            {
                var query = context.Invoices.AsQueryable();
                if (!string.IsNullOrEmpty(customerName))
                {
                    query = query.Where(i => i.Order.Customer.Name.Contains(customerName));
                }
                if (fromDate.HasValue)
                {
                    query = query.Where(i => i.Order.OrderDate >= fromDate.Value);
                }
                if (toDate.HasValue)
                {
                    query = query.Where(i => i.Order.OrderDate <= toDate.Value);
                }
                if (!string.IsNullOrEmpty(paymentStatus))
                {
                    // map user-provided status (Arabic or English) to DB value
                    var dbStatus = ToDbStatus(paymentStatus);
                    query = query.Where(i => i.PaymentStatus == dbStatus);
                }
                invoices = query.Select(i => new InvoiceVM
                {
                    Id = i.InvoiceId,
                    CustomerName = i.Order.Customer.Name,
                    InvoiceDate = i.Order.OrderDate ?? DateTime.MinValue,
                    PreviousDebt = i.CurrentAmount - (i.PaidAmount ?? 0) > 0
                                   ? i.CurrentAmount - (i.PaidAmount ?? 0)
                                   : 0,
                    currentAmount = i.CurrentAmount,
                    totalAmount = i.FinalTotal ?? 0,
                    PaidAmount = i.PaidAmount,
                    PaymentStatus = ToDisplayStatus(i.PaymentStatus ?? "Pending")
                }).ToList();
                return invoices;
            }
        }

        public static void UpdateInvoice(Invoice invoice)
        {
            using (var context = new NateeDbContext())
            {
                var existingInvoice = context.Invoices.FirstOrDefault(i => i.InvoiceId == invoice.InvoiceId);
                if (existingInvoice != null)
                {
                    // update amounts
                    existingInvoice.PaidAmount = invoice.PaidAmount;

                    // Recalculate payment status from amounts to avoid inconsistent states
                    var paid = existingInvoice.PaidAmount ?? 0m;
                    var final = existingInvoice.FinalTotal ?? (existingInvoice.CurrentAmount + (existingInvoice.PreviousDebt ?? 0m));

                    if (paid >= final && final > 0)
                    {
                        existingInvoice.PaidAmount = final;
                        existingInvoice.PaymentStatus = "Fully Paid";
                    }
                    else if (paid > 0)
                    {
                        existingInvoice.PaymentStatus = "Partially Paid";
                    }
                    else
                    {
                        existingInvoice.PaymentStatus = "Pending";
                    }

                    context.SaveChanges();
                }
            }

        }

        // Apply a payment amount to an invoice, update PaidAmount and PaymentStatus
        public static void PayInvoice(int invoiceId, decimal paymentAmount)
        {
            if (paymentAmount <= 0) return;

            using (var context = new NateeDbContext())
            {
                var invoice = context.Invoices.FirstOrDefault(i => i.InvoiceId == invoiceId);
                if (invoice == null) return;

                var currentPaid = invoice.PaidAmount ?? 0m;
                var finalTotal = invoice.FinalTotal ?? (invoice.CurrentAmount + (invoice.PreviousDebt ?? 0m));

                var remaining = Math.Max(0, finalTotal - currentPaid);
                var applied = Math.Min(paymentAmount, remaining);

                if (applied <= 0) return;

                invoice.PaidAmount = (invoice.PaidAmount ?? 0m) + applied;

                if (invoice.PaidAmount >= finalTotal && finalTotal > 0)
                {
                    invoice.PaidAmount = finalTotal;
                    invoice.PaymentStatus = "Fully Paid";
                }
                else if (invoice.PaidAmount > 0)
                {
                    invoice.PaymentStatus = "Partially Paid";
                }
                else
                {
                    invoice.PaidAmount = 0m;
                    invoice.PaymentStatus = "Pending";
                }

                // Record payment history for this applied amount
                context.PaymentHistories.Add(new PaymentHistory
                {
                    InvoiceId = invoice.InvoiceId,
                    AmountPaid = applied,
                    PaymentDate = DateTime.Now,
                    PaymentMethod = null
                });

                context.SaveChanges();
            }
        }
    }
}