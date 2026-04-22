using Natee.Models;
using Natee.Services;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Natee
{
    public partial class PayDebt : Form
    {
        private NateeDbContext _context = new NateeDbContext();
        private int _selectedCustomerId = 0;
        private decimal _currentDebt = 0;
        private bool _suppressSync = false;

        // نتيجة العملية الأخيرة (للطباعة)
        private DebtPaymentService.DebtPaymentResult? _lastResult = null;

        public PayDebt()
        {
            InitializeComponent();
            LoadCustomers();
            CustomerCombo.SelectedIndex = -1;
            IDCust.KeyDown += IDCust_KeyDown;
        }

        // ── تحميل العملاء ──────────────────────────────────────────────
        private void LoadCustomers()
        {
            var customers = _context.Customers.ToList();
            CustomerCombo.DataSource = customers;
            CustomerCombo.ValueMember = "CustomerId";
            CustomerCombo.DisplayMember = "Name";
        }

        // ── عند اختيار عميل ────────────────────────────────────────────
        private void CustomerCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomerCombo.SelectedValue == null) return;

            if (int.TryParse(CustomerCombo.SelectedValue.ToString(), out int id))
            {
                _selectedCustomerId = id;

                if (!_suppressSync)
                {
                    _suppressSync = true;
                    IDCust.Value = id;
                    _suppressSync = false;
                }

                LoadDebt(id);
            }
        }

        // ── IDCust: تحديد عميل بالـ ID عند الضغط على Enter ─────────────
        private void IDCust_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            int enteredId = (int)IDCust.Value;
            if (enteredId <= 0) return;

            var customer = _context.Customers.FirstOrDefault(c => c.CustomerId == enteredId);
            if (customer == null)
            {
                MessageBox.Show($"لا يوجد عميل بالرقم {enteredId}.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _suppressSync = true;
            CustomerCombo.SelectedValue = customer.CustomerId;
            _suppressSync = false;

            _selectedCustomerId = customer.CustomerId;
            LoadDebt(customer.CustomerId);

            e.SuppressKeyPress = true;
        }

        private void LoadDebt(int customerId)
        {
            _currentDebt = PreviousDebtService.LoadCustomerPreviousDebt(customerId);

            if (_currentDebt > 0)
            {
                DebtLabel.Text = _currentDebt.ToString("N2") + " جنيه";
                DebtLabel.ForeColor = Color.Red;
                AmountBox.Maximum = _currentDebt;
            }
            else
            {
                DebtLabel.Text = "لا يوجد دين";
                DebtLabel.ForeColor = Color.Green;
                AmountBox.Maximum = 0;
            }

            AmountBox.Value = 0;
            RemainingLabel.Text = "";
        }

        // ── عند تغيير المبلغ: عرض المتبقي بعد الدفع ───────────────────
        private void AmountBox_ValueChanged(object sender, EventArgs e)
        {
            decimal paid = AmountBox.Value;
            if (paid <= 0 || _currentDebt <= 0)
            {
                RemainingLabel.Text = "";
                return;
            }

            decimal remaining = _currentDebt - paid;
            RemainingLabel.Text = $"المتبقي بعد الدفع: {remaining:N2} جنيه";
            RemainingLabel.ForeColor = remaining > 0 ? Color.DarkOrange : Color.Green;
        }

        // ── زر تسديد ───────────────────────────────────────────────────
        // ── زر تسديد ───────────────────────────────────────────────────
        private void PayBtn_Click(object sender, EventArgs e)
        {
            if (_selectedCustomerId == 0)
            {
                MessageBox.Show("يرجى اختيار عميل أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal amount = AmountBox.Value;
            if (amount <= 0)
            {
                MessageBox.Show("يرجى إدخال مبلغ أكبر من صفر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"تأكيد تسديد مبلغ {amount:N2} جنيه للعميل: {CustomerCombo.Text}؟",
                "تأكيد",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var result = DebtPaymentService.PayCustomerDebt(_selectedCustomerId, amount);

            if (!result.Success)
            {
                MessageBox.Show(result.ErrorMessage, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _lastResult = result;

            MessageBox.Show("تم تسديد الدين بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // ── إرسال واتساب بدلاً من الطباعة ───────────────────────────
            SendWhatsAppDebtPayment(_selectedCustomerId, result);
            // ─────────────────────────────────────────────────────────────

            // تحديث الدين بعد العملية
            LoadDebt(_selectedCustomerId);
        }

        // ── إرسال رسالة واتساب بعد تسديد الدين ────────────────────────
        private void SendWhatsAppDebtPayment(int customerId, DebtPaymentService.DebtPaymentResult result)
        {
            try
            {
                // جلب رقم تليفون العميل من قاعدة البيانات
                string customerPhone;
                using (var context = new NateeDbContext())
                {
                    var customer = context.Customers.FirstOrDefault(c => c.CustomerId == customerId);
                    if (customer == null)
                    {
                        MessageBox.Show("لم يتم العثور على بيانات العميل.", "تنبيه",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    customerPhone = customer.Phone?.Trim() ?? string.Empty;
                }

                if (string.IsNullOrEmpty(customerPhone))
                {
                    MessageBox.Show("لا يوجد رقم واتساب مسجل لهذا العميل.", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // تحويل الرقم المصري إلى الصيغة الدولية (01XXXXXXXXX → 201XXXXXXXXX)
                string internationalPhone = customerPhone;
                if (internationalPhone.StartsWith("0"))
                    internationalPhone = "2" + internationalPhone;

                // بناء نص الرسالة
                string message =
                    $"تم تسديد الديون بنجاح ✅\n" +
                    $"الديون السابقة: {result.DebtBefore:N2} جنيه\n" +
                    $"إجمالي المبلغ المدفوع: {result.AmountPaid:N2} جنيه\n" +
                    $"الديون بعد الدفع: {result.DebtAfter:N2} جنيه\n" +
                    $"مع تحيات معمل الماجيك 🌟\n" +
                    $"هذه رسالة موجهة من النظام";

                // ترميز الرسالة لتناسب الـ URL
                string encodedMessage = Uri.EscapeDataString(message);

                // رابط واتساب
                string whatsappUrl = $"https://wa.me/{internationalPhone}?text={encodedMessage}";

                // فتح الرابط في المتصفح الافتراضي
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = whatsappUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء فتح واتساب: " + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }        // ── منطق الطباعة ───────────────────────────────────────────────
        private void printDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (_lastResult == null) return;

            Graphics g = e.Graphics;
            var sfRight = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Near,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };
            var sfCenter = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Near,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };

            Font titleFont = new Font("Arial", 16, FontStyle.Bold);
            Font normalFont = new Font("Arial", 12);
            Font boldFont = new Font("Arial", 12, FontStyle.Bold);

            float y = e.MarginBounds.Top;
            float w = e.MarginBounds.Width;
            float x = e.MarginBounds.Left;

            // ── العنوان ─────────────────────────────────────────────────
            g.DrawString("إيصال تسديد دين - ماجك", titleFont, Brushes.Black,
                new RectangleF(x, y, w, 30), sfCenter);
            y += 45;

            g.DrawLine(Pens.Black, x, y, e.MarginBounds.Right, y);
            y += 15;

            // ── بيانات العملية ───────────────────────────────────────────
            void DrawRow(string label, string value, Brush valueBrush)
            {
                g.DrawString(label, boldFont, Brushes.Black, new RectangleF(x, y, w, 25), sfRight);
                y += 28;
                g.DrawString(value, normalFont, valueBrush, new RectangleF(x, y, w, 25), sfRight);
                y += 35;
            }

            DrawRow("العميل:", _lastResult.CustomerName, Brushes.Black);
            DrawRow("التاريخ:", _lastResult.PaymentDate.ToString("yyyy/MM/dd  hh:mm tt"), Brushes.Black);

            // اسم البائع لو موجود
            string seller = Session.CurrentUser?.FullName ?? Session.CurrentUser?.UserName ?? "";
            if (!string.IsNullOrEmpty(seller))
                DrawRow("البائع:", seller, Brushes.Black);

            y += 5;
            g.DrawLine(Pens.Gray, x, y, e.MarginBounds.Right, y);
            y += 15;

            DrawRow("الدين قبل التسديد:", _lastResult.DebtBefore.ToString("N2") + " جنيه", Brushes.Red);
            DrawRow("المبلغ المدفوع:", _lastResult.AmountPaid.ToString("N2") + " جنيه", Brushes.DarkGreen);
            DrawRow("الدين المتبقي:", _lastResult.DebtAfter.ToString("N2") + " جنيه",
                _lastResult.DebtAfter > 0 ? Brushes.DarkOrange : Brushes.Green);

            y += 10;
            g.DrawLine(Pens.Black, x, y, e.MarginBounds.Right, y);
            y += 20;

            // رسالة لو سُدد كل الدين
            if (_lastResult.DebtAfter == 0)
            {
                g.DrawString("✓ تم تسديد كامل الدين", new Font("Arial", 13, FontStyle.Bold),
                    Brushes.Green, new RectangleF(x, y, w, 30), sfCenter);
            }
        }

       
    }
}