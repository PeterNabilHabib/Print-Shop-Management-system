using Natee.Models;
using Natee.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Natee
{
    public partial class DetailesOfInvoices : Form
    {
        public int IdOfInvoice = 0;

        // ── بيانات الفاتورة المحملة من DB ─────────────────────────
        private string _customerName = string.Empty;
        private string _customerPhone = string.Empty;
        private DateTime _invoiceDate = DateTime.MinValue;
        private decimal _previousDebt = 0;
        private decimal _currentAmount = 0;
        private decimal _finalTotal = 0;
        private decimal _paidAmount = 0;
        private string _paymentStatus = string.Empty;
        // ──────────────────────────────────────────────────────────

        public DetailesOfInvoices()
        {
            InitializeComponent();
            this.Shown += DetailesOfInvoices_Shown;
            printDocument1.PrintPage += PrintDocument1_PrintPage;
        }

        private void DetailesOfInvoices_Shown(object? sender, EventArgs e)
        {
            if (IdOfInvoice > 0)
                loadData();
            else
                MessageBox.Show("يرجى اختيار فاتورة أولاً.");
        }

        private void loadData()
        {
            using (var context = new NateeDbContext())
            {
                // ── جلب بيانات الفاتورة الكاملة ──────────────────
                var invoice = context.Invoices
                    .Where(i => i.InvoiceId == IdOfInvoice)
                    .Select(i => new
                    {
                        CustomerName = i.Order.Customer.Name,
                        CustomerPhone = i.Order.Customer.Phone,
                        OrderDate = i.Order.OrderDate,
                        PreviousDebt = i.PreviousDebt ?? 0,
                        CurrentAmount = i.CurrentAmount,
                        FinalTotal = i.FinalTotal ?? 0,
                        PaidAmount = i.PaidAmount ?? 0,
                        PaymentStatus = i.PaymentStatus ?? "Pending"
                    })
                    .FirstOrDefault();

                if (invoice == null)
                {
                    MessageBox.Show("لم يتم العثور على الفاتورة.");
                    return;
                }

                // حفظ البيانات في الـ fields
                _customerName = invoice.CustomerName;
                _customerPhone = invoice.CustomerPhone;
                _invoiceDate = invoice.OrderDate ?? DateTime.MinValue;
                _previousDebt = invoice.PreviousDebt;
                _currentAmount = invoice.CurrentAmount;
                _finalTotal = invoice.FinalTotal;
                _paidAmount = invoice.PaidAmount;
                _paymentStatus = invoice.PaymentStatus switch
                {
                    "Fully Paid" => "مدفوع",
                    "Partially Paid" => "مدفوع جزئياً",
                    _ => "غير مدفوع"
                };

                // ── عرض التاريخ واسم العميل في الـ Labels ─────────
                date.Text = _invoiceDate != DateTime.MinValue
                                ? _invoiceDate.ToString("yyyy/MM/dd")
                                : "—";
                CustName.Text = _customerName;

                // ── جلب الخدمات ───────────────────────────────────
                var Items = context.Invoices
                    .Where(i => i.InvoiceId == IdOfInvoice)
                    .SelectMany(i => i.Order.OrderItems)
                    .Select(oi => new
                    {
                        ServiceName = oi.Service.ServiceName,
                        Quantity = oi.Quantity,
                        Price = oi.SoldPrice,
                        TotalPrice = oi.Quantity * oi.SoldPrice
                    })
                    .ToList();

                DgvInvoiceItems.DataSource = Items;
            }

            // تسميات الأعمدة
            if (DgvInvoiceItems.Columns.Count > 0)
            {
                if (DgvInvoiceItems.Columns.Contains("ServiceName"))
                    DgvInvoiceItems.Columns["ServiceName"].HeaderText = "اسم الخدمة";
                if (DgvInvoiceItems.Columns.Contains("Quantity"))
                    DgvInvoiceItems.Columns["Quantity"].HeaderText = "الكمية";
                if (DgvInvoiceItems.Columns.Contains("Price"))
                    DgvInvoiceItems.Columns["Price"].HeaderText = "السعر";
                if (DgvInvoiceItems.Columns.Contains("TotalPrice"))
                    DgvInvoiceItems.Columns["TotalPrice"].HeaderText = "الإجمالي";
            }
        }

        private void printBtn_Click(object sender, EventArgs e)
        {
            try
            {
                printPreviewDialog1.Document = printDocument1;
                printPreviewDialog1.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء التحضير للطباعة: " + ex.Message);
            }
        }

        private void PrintDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font font = new Font("Arial", 12);
            Font boldFont = new Font("Arial", 14, FontStyle.Bold);
            float yPos = e.MarginBounds.Top;
            float padding = 10f;

            // ── StringFormats ─────────────────────────────────────
            var sfRight = new StringFormat()
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Near,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };
            var sfCenter = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Near,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };

            // ── رأس الفاتورة ──────────────────────────────────────
            g.DrawString(
                "فاتورة مبيعات - ماجك",
                new Font("Arial", 18, FontStyle.Bold),
                Brushes.Black,
                new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width, 30),
                sfCenter);
            yPos += 40;

            // التاريخ
            string dateStr = _invoiceDate != DateTime.MinValue
                             ? _invoiceDate.ToString("yyyy/MM/dd HH:mm")
                             : DateTime.Now.ToString("yyyy/MM/dd HH:mm");
            g.DrawString(
                $"التاريخ: {dateStr}",
                font, Brushes.Black,
                new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width, 20),
                sfRight);
            yPos += 25;

            // البائع
            string seller = Session.CurrentUser?.FullName ?? Session.CurrentUser?.UserName ?? string.Empty;
            if (!string.IsNullOrEmpty(seller))
            {
                g.DrawString(
                    $"البائع: {seller}",
                    font, Brushes.Black,
                    new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width, 20),
                    sfRight);
                yPos += 25;
            }

            // اسم العميل
            g.DrawString(
                $"العميل: {_customerName}",
                font, Brushes.Black,
                new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width, 20),
                sfRight);
            yPos += 35;

            // ── جدول الخدمات ──────────────────────────────────────
            float pageWidth = e.MarginBounds.Width;
            float right = e.MarginBounds.Right;
            float totalWidth = 100f;
            float qtyWidth = 80f;
            float priceWidth = 100f;
            float serviceWidth = pageWidth - (totalWidth + qtyWidth + priceWidth + padding * 4);
            if (serviceWidth < 100f) serviceWidth = 100f;

            float xTotal = right - totalWidth;
            float xQty = xTotal - qtyWidth - padding;
            float xPrice = xQty - priceWidth - padding;
            float xService = e.MarginBounds.Left + padding;

            // رؤوس الأعمدة
            g.DrawString("الخدمة", font, Brushes.Black, new RectangleF(xService, yPos, serviceWidth, 20), sfRight);
            g.DrawString("السعر", font, Brushes.Black, new RectangleF(xPrice, yPos, priceWidth, 20), sfCenter);
            g.DrawString("الكمية", font, Brushes.Black, new RectangleF(xQty, yPos, qtyWidth, 20), sfCenter);
            g.DrawString("الإجمالي", font, Brushes.Black, new RectangleF(xTotal, yPos, totalWidth, 20), sfCenter);
            yPos += 25;
            g.DrawLine(Pens.Black, e.MarginBounds.Left, yPos, e.MarginBounds.Right, yPos);
            yPos += 10;

            // صفوف الخدمات
            foreach (DataGridViewRow row in DgvInvoiceItems.Rows)
            {
                if (row.IsNewRow) continue;

                string service = row.Cells.Count > 0 ? (row.Cells[0].Value?.ToString() ?? "") : "";
                string qty = row.Cells.Count > 1 ? (row.Cells[1].Value?.ToString() ?? "") : "";
                string price = row.Cells.Count > 2 ? (row.Cells[2].Value?.ToString() ?? "") : "";
                string total = row.Cells.Count > 3 ? (row.Cells[3].Value?.ToString() ?? "") : "";

                g.DrawString(service, font, Brushes.Black, new RectangleF(xService, yPos, serviceWidth, 20), sfRight);
                g.DrawString(price, font, Brushes.Black, new RectangleF(xPrice, yPos, priceWidth, 20), sfCenter);
                g.DrawString(qty, font, Brushes.Black, new RectangleF(xQty, yPos, qtyWidth, 20), sfCenter);
                g.DrawString(total, font, Brushes.Black, new RectangleF(xTotal, yPos, totalWidth, 20), sfCenter);
                yPos += 30;

                if (yPos + 120 > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            // ── ملخص المبالغ ──────────────────────────────────────
            yPos += 10;
            g.DrawLine(Pens.Black, e.MarginBounds.Left, yPos, e.MarginBounds.Right, yPos);
            yPos += 15;

            // الدين السابق
            string prevDebtDisplay = _previousDebt > 0
                                     ? _previousDebt.ToString("N2")
                                     : "لا يوجد دين سابق";
            g.DrawString(
                $"الدين السابق: {prevDebtDisplay}",
                boldFont, Brushes.DarkRed,
                new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width - padding, 30),
                sfRight);
            yPos += 35;

            // إجمالي الفاتورة (CurrentAmount فقط)
            g.DrawString(
                $"إجمالي الفاتورة: {_currentAmount:N2}",
                boldFont, Brushes.Black,
                new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width - padding, 30),
                sfRight);
            yPos += 35;

            // الإجمالي الكلي (مع الديون)
            g.DrawString(
                $"الإجمالي الكلي (مع الديون): {_finalTotal:N2}",
                boldFont, Brushes.Black,
                new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width - padding, 30),
                sfRight);
            yPos += 35;

            // المبلغ المدفوع
            g.DrawString(
                $"المبلغ المدفوع: {_paidAmount:N2}",
                boldFont, Brushes.DarkGreen,
                new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width - padding, 30),
                sfRight);
            yPos += 35;

            // المتبقي
            decimal remaining = _finalTotal - _paidAmount;
            g.DrawString(
                $"المتبقي: {remaining:N2}",
                boldFont, remaining > 0 ? Brushes.Red : Brushes.DarkGreen,
                new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width - padding, 30),
                sfRight);
            yPos += 35;

            // حالة الدفع
            g.DrawString(
                $"حالة الدفع: {_paymentStatus}",
                boldFont, Brushes.Black,
                new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width - padding, 30),
                sfRight);

            e.HasMorePages = false;
        }
    }
}