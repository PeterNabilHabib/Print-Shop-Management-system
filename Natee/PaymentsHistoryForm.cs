using Natee.Models;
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
    public partial class PaymentsHistoryForm : Form
    {
        private bool _suppressSync = false;

        public PaymentsHistoryForm()
        {
            InitializeComponent();
            LoadCustomers();

            // ── ربط أحداث المزامنة بين IDCust و CustomerCombo ──────────
            IDCust.KeyDown += IDCust_KeyDown;

            // ── ربط زر تحميل ────────────────────────────────────────────
            btnLoad.Click += BtnLoad_Click;
        }

        // ── تحميل العملاء في الكومبو ─────────────────────────────────────
        private void LoadCustomers()
        {
            using (var context = new NateeDbContext())
            {
                var customers = context.Customers
                    .OrderBy(c => c.Name)
                    .Select(c => new { Id = c.CustomerId, Name = c.Name })
                    .ToList();

                var list = customers.ToList<dynamic>().Prepend(new { Id = 0, Name = "الكل" })
                    .Select(c => new { Id = (int)c.Id, Name = (string)c.Name })
                    .ToList();

                // بناء قائمة نظيفة
                var finalList = customers
                    .Select(c => new { Id = c.Id, Name = c.Name })
                    .ToList<object>();

                var allItem = new { Id = 0, Name = "الكل" };

                CustomerCombo.DisplayMember = "Name";
                CustomerCombo.ValueMember = "Id";

                var bindingList = customers
                    .Select(c => new CustomerItem { Id = c.Id, Name = c.Name })
                    .ToList();
                bindingList.Insert(0, new CustomerItem { Id = 0, Name = "الكل" });

                CustomerCombo.DataSource = bindingList;
                CustomerCombo.SelectedIndex = 0;
            }
        }

        // ── عند تغيير الكومبو: مزامنة IDCust ────────────────────────────
        private void CustomerCombo_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (CustomerCombo.SelectedValue == null) return;
            if (!int.TryParse(CustomerCombo.SelectedValue.ToString(), out int customerId)) return;

            // مزامنة IDCust بدون إعادة تشغيل حدث IDCust
            if (!_suppressSync)
            {
                _suppressSync = true;
                IDCust.Value = customerId;
                _suppressSync = false;
            }
        }

        // ── عند كتابة رقم في IDCust والضغط على Enter ────────────────────
        private void IDCust_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            int enteredId = (int)IDCust.Value;

            if (!_suppressSync)
            {
                _suppressSync = true;

                if (enteredId == 0)
                {
                    // اختر "الكل"
                    CustomerCombo.SelectedIndex = 0;
                }
                else
                {
                    // ابحث عن العميل في الكومبو وحدده
                    for (int i = 0; i < CustomerCombo.Items.Count; i++)
                    {
                        var item = CustomerCombo.Items[i] as CustomerItem;
                        if (item != null && item.Id == enteredId)
                        {
                            CustomerCombo.SelectedIndex = i;
                            break;
                        }
                    }
                }

                _suppressSync = false;
            }

            e.SuppressKeyPress = true; // منع صوت البيب
        }

        // ── زر تحميل: فلترة بالتاريخ والعميل ───────────────────────────
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(CustomerCombo.SelectedValue?.ToString(), out int customerId))
                customerId = 0;

            DateTime from = FromDate.Value.Date;
            DateTime to = ToDate.Value.Date.AddDays(1).AddSeconds(-1); // نهاية اليوم

            if (from > to)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadPaymentsByFilter(customerId, from, to);
        }

        // ── تحميل البيانات بالفلتر ───────────────────────────────────────
        private void LoadPaymentsByFilter(int customerId, DateTime from, DateTime to)
        {
            using (var context = new NateeDbContext())
            {
                var query = context.PaymentHistories
                    .Where(ph => ph.Invoice != null && ph.Invoice.Order != null);

                // فلتر العميل
                if (customerId != 0)
                    query = query.Where(ph => ph.Invoice.Order.CustomerId == customerId);

                // فلتر التاريخ
                query = query.Where(ph => ph.PaymentDate >= from && ph.PaymentDate <= to);

                var list = query
                    .OrderByDescending(ph => ph.PaymentDate)
                    .Select(ph => new
                    {
                        ph.PaymentId,
                        InvoiceId = ph.InvoiceId,
                        CustomerName = ph.Invoice.Order.Customer.Name,
                        OrderId = ph.Invoice.OrderId,
                        ph.AmountPaid,
                        PaymentDate = ph.PaymentDate,
                        ph.PaymentMethod
                    })
                    .ToList();

                DgvPayments.DataSource = list;

                // تسميات الأعمدة
                if (DgvPayments.Columns.Count > 0)
                {
                    if (DgvPayments.Columns["PaymentId"] != null) DgvPayments.Columns["PaymentId"].HeaderText = "م";
                    if (DgvPayments.Columns["InvoiceId"] != null) DgvPayments.Columns["InvoiceId"].HeaderText = "رقم الفاتورة";
                    if (DgvPayments.Columns["OrderId"] != null) DgvPayments.Columns["OrderId"].HeaderText = "رقم الطلب";
                    if (DgvPayments.Columns["CustomerName"] != null) DgvPayments.Columns["CustomerName"].HeaderText = "العميل";
                    if (DgvPayments.Columns["AmountPaid"] != null)
                    {
                        DgvPayments.Columns["AmountPaid"].HeaderText = "المبلغ";
                        DgvPayments.Columns["AmountPaid"].DefaultCellStyle.Format = "N2";
                    }
                    if (DgvPayments.Columns["PaymentDate"] != null)
                    {
                        DgvPayments.Columns["PaymentDate"].HeaderText = "التاريخ";
                        DgvPayments.Columns["PaymentDate"].DefaultCellStyle.Format = "g";
                    }
                    if (DgvPayments.Columns["PaymentMethod"] != null)
                        DgvPayments.Columns["PaymentMethod"].HeaderText = "طريقة الدفع";
                }

                // عرض إجمالي المبالغ في أسفل
                decimal total = list.Sum(x => x.AmountPaid ?? 0);
                MessageBox.Show(
                    $"عدد السجلات: {list.Count}\nإجمالي المبالغ: {total:N2} جنيه",
                    "نتيجة البحث",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // ── Helper Class للكومبو ─────────────────────────────────────────
        private class CustomerItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public override string ToString() => Name;
        }

        private void PaymentsHistoryForm_Load(object sender, EventArgs e)
        {
            // تحميل مبدئي بتاريخ اليوم
            FromDate.Value = DateTime.Today;
            ToDate.Value = DateTime.Today;
        }

        private void LoadPaymentsForCustomer(int customerId)
        {
            // احتفظ بالدالة القديمة للتوافق — بتنادي الجديدة بتاريخ اليوم
            LoadPaymentsByFilter(customerId, DateTime.Today, DateTime.Today.AddDays(1).AddSeconds(-1));
        }
    }
}