using Natee.Models;
using Natee.Services;
using Natee.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// removed Microsoft.EntityFrameworkcore and WinFormsApp1.ManagerService to avoid missing references

namespace Natee
{
    public partial class MakeInvoice : Form
    {
        private NateeDbContext _context = new NateeDbContext();
        private BindingList<InvoiceItemViewModel> _invoiceItems = new BindingList<InvoiceItemViewModel>();
        int selectedCustomerId = 0;
        int? catId = null;
        int IdOfService = 0;
        // flag لمنع التعارض بين حدثَي CustomerCombo و numericUpDown2
        private bool _suppressSync = false;

        public MakeInvoice()
        {
            InitializeComponent();
            LoadCustomerDataInCombo();
            LoadCategoriesData();
            InitializeCalculationEvents();
            LoadStatusDataInCombo();
            DGVItems.DataSource = _invoiceItems;
            ConfigureDGVItems();
            CustomerCombo.SelectedIndex = -1;

            // ربط أحداث المزامنة
            numericUpDown2.KeyDown += numericUpDown2_KeyDown;
        }

        private void ConfigureDGVItems()
        {
            // Ensure DataSource is set before accessing columns
            DGVItems.AutoGenerateColumns = true;

            // If columns already generated, set headers; otherwise they will be set after binding
            if (DGVItems.Columns.Count > 0)
            {
                if (DGVItems.Columns["ServiceId"] != null)
                    DGVItems.Columns["ServiceId"].Visible = false;

                if (DGVItems.Columns["ServiceName"] != null)
                    DGVItems.Columns["ServiceName"].HeaderText = "اسم الخدمة";

                if (DGVItems.Columns["UnitPrice"] != null)
                    DGVItems.Columns["UnitPrice"].HeaderText = "سعر الوحدة";

                if (DGVItems.Columns["Quantity"] != null)
                    DGVItems.Columns["Quantity"].HeaderText = "الكمية";

                if (DGVItems.Columns["Total"] != null)
                    DGVItems.Columns["Total"].HeaderText = "الإجمالي";
            }
            else
            {
                // if columns not generated yet, handle DataBindingComplete to set headers when ready
                DGVItems.DataBindingComplete -= DGVItems_DataBindingComplete;
                DGVItems.DataBindingComplete += DGVItems_DataBindingComplete;
            }

            DGVItems.Refresh();
        }

        private void DGVItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (DGVItems.Columns["ServiceId"] != null)
                DGVItems.Columns["ServiceId"].Visible = false;

            if (DGVItems.Columns["ServiceName"] != null)
                DGVItems.Columns["ServiceName"].HeaderText = "اسم الخدمة";

            if (DGVItems.Columns["UnitPrice"] != null)
                DGVItems.Columns["UnitPrice"].HeaderText = "سعر الوحدة";

            if (DGVItems.Columns["Quantity"] != null)
                DGVItems.Columns["Quantity"].HeaderText = "الكمية";

            if (DGVItems.Columns["Total"] != null)
                DGVItems.Columns["Total"].HeaderText = "الإجمالي";

            // Unsubscribe to avoid repeated calls
            DGVItems.DataBindingComplete -= DGVItems_DataBindingComplete;
        }

        private void LoadCustomerPrices(int customerId, int? categoryId = null)
        {
            using (var context = new Natee.Models.NateeDbContext())
            {

                var q = context.CustomerPrices
                    .Where(cp => cp.CustomerId == customerId && cp.Service.IsActive == true);

                if (categoryId.HasValue && categoryId.Value != 0)
                {
                    q = q.Where(cp => cp.Service.CategoryId == categoryId.Value);
                }

                var displayList = q.Select(cp => new
                {
                    ServiceName = cp.Service.ServiceName,
                    Price = cp.CustomPrice,
                    ServiceId = cp.ServiceId
                }).ToList();

                DGVCrudPrices.DataSource = displayList;

                // تنسيق أسماء الأعمدة (اختياري)
                if (DGVCrudPrices.Columns["ServiceName"] != null)
                    DGVCrudPrices.Columns["ServiceName"].HeaderText = "اسم الخدمة";

                if (DGVCrudPrices.Columns["Price"] != null)
                    DGVCrudPrices.Columns["Price"].HeaderText = "السعر الخاص";

                // إخفاء الـ ID عشان مش محتاجين نظهره للمستخدم
                if (DGVCrudPrices.Columns["ServiceId"] != null)
                    DGVCrudPrices.Columns["ServiceId"].Visible = false;


            }
        }
        private void LoadCustomerPreviousDebt(int customerId)
        {

            var totalDebt = PreviousDebtService.LoadCustomerPreviousDebt(customerId);
            // عرض الدين السابق في الحقل المخصص "PreviousDebtText" بدل الحقل "previous"
            if (totalDebt > 0)
            {
                PreviousDebtText.Text = totalDebt.ToString("N2");
                PreviousDebtText.ForeColor = Color.Red; // ديون
            }
            else
            {
                PreviousDebtText.Text = "لا يوجد دين سابق";
                PreviousDebtText.ForeColor = Color.Black; // لا يوجد دين ولا رصيد
            }
        }

        private void LoadCustomerDataInCombo()
        {
            var Customers = _context.Customers.ToList();
            CustomerCombo.DataSource = Customers;
            CustomerCombo.ValueMember = "CustomerId";
            CustomerCombo.DisplayMember = "Name";
        }
        private void LoadStatusDataInCombo()
        {
            // عرض الحالة بالعربية للمستخدم، لكن عند الحفظ نحولها إلى القيم الإنجليزية المتوقعة في قاعدة البيانات
            var statusList = new List<string> { "مدفوع", "غير مدفوع", "مدفوع جزئياً" };
            comboBox1.DataSource = statusList;

        }

        // helper to map Arabic UI status to stored English values
        private string MapStatusToStored(string arabicStatus)
        {
            if (string.IsNullOrEmpty(arabicStatus)) return "Pending";

            return arabicStatus switch
            {
                "مدفوع" => "Fully Paid",
                "غير مدفوع" => "Pending",
                "مدفوع جزئياً" => "Partially Paid",
                _ => "Pending",
            };
        }

        private void LoadCategoriesData()
        {
            var categories = _context.Categories.ToList();

            // إضافة خيار "الكل" برقم0
            var allItem = new Category { CategoryId = 0, CategoryName = "كل الفئات" };
            var list = new List<Category> { allItem };
            list.AddRange(categories);

            Catcombo.DataSource = list;
            Catcombo.ValueMember = "CategoryId";
            Catcombo.DisplayMember = "CategoryName";
        }

        private void CustomerCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomerCombo.SelectedValue == null)
            {
                DGVCrudPrices.DataSource = null;
                return;
            }

            if (!int.TryParse(CustomerCombo.SelectedValue.ToString(), out int parsedCustomerId))
            {
                DGVCrudPrices.DataSource = null;
                return;
            }

            this.selectedCustomerId = parsedCustomerId;

            // مزامنة numericUpDown2 بدون تفعيل حدثه
            if (!_suppressSync)
            {
                _suppressSync = true;
                numericUpDown2.Value = parsedCustomerId;
                _suppressSync = false;
            }

            this.catId = null;
            if (Catcombo.SelectedValue != null && int.TryParse(Catcombo.SelectedValue.ToString(), out int cid) && cid != 0)
                this.catId = cid;

            LoadCustomerPreviousDebt(this.selectedCustomerId);
            LoadCustomerPrices(this.selectedCustomerId, this.catId);
        }

        private void Catcombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // When category changes, parse selected category and reload prices for currently selected customer (if any)
            if (Catcombo.SelectedValue == null)
            {
                this.catId = null;
            }
            else if (int.TryParse(Catcombo.SelectedValue.ToString(), out int parsedCatId) && parsedCatId != 0)
            {
                this.catId = parsedCatId;
            }
            else
            {
                this.catId = null; // treat0 or unparsable as "all"
            }

            if (CustomerCombo.SelectedValue != null && int.TryParse(CustomerCombo.SelectedValue.ToString(), out int custId))
            {
                this.selectedCustomerId = custId;
                LoadCustomerPrices(this.selectedCustomerId, this.catId);
            }
            else
            {
                // no customer selected -> clear grid
                DGVCrudPrices.DataSource = null;
            }
        }

        private void DGVCrudPrices_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("يرجى اختيار عميل أولاً");
            }
            else
            {
                if (DGVCrudPrices.SelectedRows.Count == 0)
                {
                    return;
                }


                var data = DGVCrudPrices.SelectedRows[0];

                string GetSafeCellValue(string columnName)
                {
                    return data.Cells[columnName]?.Value?.ToString() ?? string.Empty;
                }

                if (int.TryParse(GetSafeCellValue("ServiceId"), out int selectedId))
                {
                    IdOfService = selectedId;
                }

                NameService.Text = GetSafeCellValue("ServiceName");
                ServicePrice.Text = GetSafeCellValue("Price");
                CustomerCombo.Enabled = false; // منع تغيير العميل بعد اختيار الخدمة
                numericUpDown2.Enabled = false; // منع تغيير العميل عن طريق الـ numericUpDown2 بعد اختيار الخدمة

            }
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (IdOfService == 0 || string.IsNullOrEmpty(NameService.Text))
            {
                MessageBox.Show("يرجى اختيار خدمة أولاً");
                return;
            }
            if (numericUpDown1.Value <= 0)
            {
                MessageBox.Show("حدد الكمية");
                return;
            }

            // إنشاء عنصر جديد من الـ ViewModel
            var newItem = new InvoiceItemViewModel
            {
                ServiceId = IdOfService,
                ServiceName = NameService.Text,
                UnitPrice = decimal.Parse(ServicePrice.Text),
                Quantity = (int)numericUpDown1.Value
            };

            // التحقق إذا كانت الخدمة مadded مسبقاً لتحديث الكمية بدلاً من إضافة سطر جديد
            var existingItem = _invoiceItems.FirstOrDefault(x => x.ServiceId == newItem.ServiceId);
            if (existingItem != null)
            {
                existingItem.Quantity += newItem.Quantity;
                DGVItems.Refresh(); // لتحديث القيمة في الجدول
            }

            else
            {
                _invoiceItems.Add(newItem);
            }

            // حساب إجمالي الفاتورة الكلي
            UpdateTotalInvoiceAmount();

            // إعادة ضبط الحقول
            ResetServiceFields();

        }
        private void UpdateTotalInvoiceAmount()
        {
            decimal total = _invoiceItems.Sum(x => x.Total);
            TotalAmount.Text = total.ToString("N2");
        }

        private void ResetServiceFields()
        {
            IdOfService = 0;
            NameService.Clear();
            ServicePrice.Clear();
            numericUpDown1.Value = 1;
        }


        // ============================================================
        // استبدل الميثود CompleteAndPrint_Click الموجودة في MakeInvoice.cs
        // بالكود التالي كاملاً
        // ============================================================

        private void CompleteAndPrint_Click(object sender, EventArgs e)
        {
            if (_invoiceItems.Count == 0)
            {
                MessageBox.Show("الفاتورة فارغة! يرجى إضافة خدمات أولاً.");
                return;
            }

            try
            {
                using (var context = new NateeDbContext())
                {
                    using (var transaction = context.Database.BeginTransaction())
                    {
                        try
                        {
                            //1. إنشاء الطلب (Order)
                            decimal orderTotal = _invoiceItems.Sum(x => x.Total);
                            var newOrder = new Order
                            {
                                CustomerId = selectedCustomerId,
                                OrderDate = DateTime.Now,
                                TotalAmount = orderTotal,
                                CreatedByUserId = Session.CurrentUser?.UserId
                            };

                            context.Orders.Add(newOrder);
                            context.SaveChanges();

                            //2. إضافة تفاصيل الطلب (OrderItems)
                            foreach (var item in _invoiceItems)
                            {
                                var orderItem = new OrderItem
                                {
                                    OrderId = newOrder.OrderId,
                                    ServiceId = item.ServiceId,
                                    Quantity = item.Quantity,
                                    SoldPrice = item.UnitPrice
                                };
                                context.OrderItems.Add(orderItem);
                            }

                            //3. حساب الديون والمبالغ النهائية وحالة الدفع
                            decimal previousDebt = 0;
                            if (selectedCustomerId != 0)
                                previousDebt = PreviousDebtService.LoadCustomerPreviousDebt(selectedCustomerId);

                            decimal paidTotal = decimal.TryParse(textBox1.Text, out decimal p) ? p : 0;

                            var orderIds = context.Orders
                                .Where(o => o.CustomerId == selectedCustomerId)
                                .Select(o => o.OrderId)
                                .ToList();

                            var unpaidInvoices = context.Invoices
                                .Where(i => orderIds.Contains(i.OrderId) && ((i.FinalTotal ?? 0) - (i.PaidAmount ?? 0)) > 0)
                                .OrderBy(i => i.InvoiceId)
                                .ToList();

                            decimal remainingToAllocate = paidTotal;
                            decimal allocatedToPrevious = 0;

                            foreach (var inv in unpaidInvoices)
                            {
                                if (remainingToAllocate <= 0) break;

                                decimal due = (inv.FinalTotal ?? 0) - (inv.PaidAmount ?? 0);
                                if (due <= 0) continue;

                                decimal apply = Math.Min(remainingToAllocate, due);
                                inv.PaidAmount = (inv.PaidAmount ?? 0) + apply;
                                remainingToAllocate -= apply;
                                allocatedToPrevious += apply;

                                context.PaymentHistories.Add(new PaymentHistory
                                {
                                    InvoiceId = inv.InvoiceId,
                                    AmountPaid = apply,
                                    PaymentDate = DateTime.Now,
                                    PaymentMethod = null
                                });

                                if ((inv.PaidAmount ?? 0) >= (inv.FinalTotal ?? 0) && (inv.FinalTotal ?? 0) > 0)
                                    inv.PaymentStatus = "Fully Paid";
                                else if ((inv.PaidAmount ?? 0) > 0)
                                    inv.PaymentStatus = "Partially Paid";
                                else
                                    inv.PaymentStatus = "Pending";

                                context.Invoices.Update(inv);
                            }

                            decimal previousDebtAfter = Math.Max(0, previousDebt - allocatedToPrevious);
                            decimal paidToCurrent = remainingToAllocate;
                            decimal finalTotalForNew = previousDebtAfter + orderTotal;

                            string statusStoredForNew;
                            if (paidToCurrent >= finalTotalForNew && finalTotalForNew > 0) statusStoredForNew = "Fully Paid";
                            else if (paidToCurrent > 0) statusStoredForNew = "Partially Paid";
                            else statusStoredForNew = "Pending";

                            var newInvoice = new Invoice
                            {
                                OrderId = newOrder.OrderId,
                                PreviousDebt = previousDebtAfter,
                                CurrentAmount = orderTotal,
                                FinalTotal = finalTotalForNew,
                                PaidAmount = paidToCurrent,
                                PaymentStatus = statusStoredForNew
                            };

                            context.Invoices.Add(newInvoice);

                            if (paidToCurrent > 0)
                            {
                                context.PaymentHistories.Add(new PaymentHistory
                                {
                                    Invoice = newInvoice,
                                    AmountPaid = paidToCurrent,
                                    PaymentDate = DateTime.Now,
                                    PaymentMethod = null
                                });
                            }

                            context.SaveChanges();
                            transaction.Commit();

                            MessageBox.Show($"تم حفظ الفاتورة بنجاح برقم: {newInvoice.InvoiceId}");

                            // ── إرسال واتساب بدلاً من الطباعة ─────────────────────────
                            // الإجمالي الكلي = الديون السابقة الأصلية + الفاتورة الحالية
                            decimal totalForMessage = previousDebt + orderTotal;
                            SendWhatsAppMessage(selectedCustomerId, previousDebt, orderTotal, totalForMessage, paidTotal);
                            // ────────────────────────────────────────────────────────────

                            ClearForm();
                            CustomerCombo.Enabled = true;
                            numericUpDown2.Enabled = true;
                        }
                        catch (Exception ex)
                        {
                            try { transaction.Rollback(); } catch { }
                            MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ غير متوقع: " + ex.Message);
            }
        }

        
        /// <summary>
        /// يفتح واتساب ويب أو تطبيق الواتساب برسالة جاهزة للإرسال للعميل
        /// </summary>
        private void SendWhatsAppMessage(int customerId, decimal previousDebt, decimal currentAmount, decimal finalTotal, decimal paidAmount)
        {
            try
            {
                // جلب رقم هاتف العميل من قاعدة البيانات
                string customerPhone = "";
                using (var ctx = new NateeDbContext())
                {
                    var customer = ctx.Customers.FirstOrDefault(c => c.CustomerId == customerId);
                    if (customer == null)
                    {
                        MessageBox.Show("لم يتم العثور على بيانات العميل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    customerPhone = customer.Phone?.Trim() ?? "";
                }

                if (string.IsNullOrEmpty(customerPhone))
                {
                    MessageBox.Show("لا يوجد رقم هاتف مسجل لهذا العميل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // تحويل الرقم المصري إلى صيغة دولية
                // مثال: 01012345678 → 201012345678
                string internationalPhone = customerPhone;
                if (internationalPhone.StartsWith("0"))
                    internationalPhone = "2" + internationalPhone; // كود مصر = 20

                // حساب الدين المتبقي
                decimal remainingDebt = Math.Max(0, finalTotal - paidAmount);

                // بناء نص الرسالة
                string message =
                    $"تم عمل الفاتورة بنجاح 🧾\n" +
                    $"إجمالي الديون السابقة: {previousDebt:N2} جنيه\n" +
                    $"إجمالي الفاتورة الحالية: {currentAmount:N2} جنيه\n" +
                    $"الإجمالي الكلي: {finalTotal:N2} جنيه\n" +
                    $"المبلغ المدفوع: {paidAmount:N2} جنيه\n" +
                    $"الدين المتبقي: {remainingDebt:N2} جنيه\n\n" +
                    $"مع تحيات معمل الماجيك 🌟\n" +
                    $"هذه رسالة موجهة من النظام";

                // ترميز الرسالة لاستخدامها في URL
                string encodedMessage = Uri.EscapeDataString(message);

                // بناء رابط واتساب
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
                MessageBox.Show("حدث خطأ أثناء فتح واتساب: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeCalculationEvents()
        {
            // عند تغيير الإجمالي الكلي أو الخصم أو المدفوع يتم تحديث المتبقي
            TotalAmount.TextChanged += CalculateFinals;
            textBox1.TextChanged += CalculateFinals; // textBox1 هو المدفوع
        }

        private void CalculateFinals(object sender, EventArgs e)
        {
            decimal total = 0, paid = 0, previousDebt = 0;

            decimal.TryParse(TotalAmount.Text, out total);
            decimal.TryParse(textBox1.Text, out paid);

            if (selectedCustomerId != 0)
            {
                try
                {
                    previousDebt = PreviousDebtService.LoadCustomerPreviousDebt(selectedCustomerId);
                }
                catch
                {
                    previousDebt = 0;
                }
            }

            // المبلغ النهائي بعد إضافة الدين السابق
            decimal finalTotal = previousDebt + total;

            // المبلغ المتبقي
            decimal remaining = finalTotal - paid;

            // نعرض المتبقي في الحقل المخصص (مراعاة الاستخدام الحالي للحقل 'previous')
            previous.Text = remaining.ToString("N2");

            // ضبط حالة الدفع في comboBox1 بناءً على نتيجة الدفع (عرض عربي للمستخدم)
            string statusArabic;
            if (paid >= finalTotal && finalTotal > 0) statusArabic = "مدفوع";
            else if (paid > 0) statusArabic = "مدفوع جزئياً";
            else statusArabic = "غير مدفوع";

            // تأكد أن العنصر موجود ثم اختاره
            if (comboBox1.Items.Contains(statusArabic))
            {
                comboBox1.SelectedItem = statusArabic;
            }
        }
        private void ClearForm()
        {
            //1. تفريغ قائمة العناصر المرتبطة بالجدول
            _invoiceItems.Clear();
            DGVItems.DataSource = null;
            DGVItems.DataSource = _invoiceItems;

            // reconfigure headers after rebinding
            ConfigureDGVItems();

            //2. إعادة تفعيل اختيار العميل وتصفير الحقول الأساسية
            CustomerCombo.Enabled = true;
            CustomerCombo.SelectedIndex = -1;
            Catcombo.SelectedIndex = -1;
            DGVCrudPrices.DataSource = null;

            //3. تصفير حقول الخدمة الحالية
            IdOfService = 0;
            NameService.Clear();
            ServicePrice.Clear();
            numericUpDown1.Value = 1;

            //4. تصفير المبالغ المالية
            TotalAmount.Text = "0.00";
            textBox1.Clear(); // المدفوع
            previous.Clear(); // المتبقي
            PreviousDebtText.Text = "";

            //5. إعادة حالة الدفع للوضع الافتراضي
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }

        private void printDoc_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font font = new Font("Arial", 12);
            float yPos = e.MarginBounds.Top;

            // StringFormats for RTL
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

            var sfLeft = new StringFormat()
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Near,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };

            // رأس الفاتورة - محاذاة إلى اليمين
            g.DrawString("فاتورة مبيعات - ماجك", new Font("Arial", 18, FontStyle.Bold), Brushes.Black, new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width, 30), sfCenter);
            yPos += 40;
            g.DrawString($"التاريخ: {DateTime.Now}", font, Brushes.Black, new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width, 20), sfRight);
            yPos += 25;

            // عرض اسم البائع إذا تم تسجيل دخول مستخدم
            string seller = Session.CurrentUser?.FullName ?? Session.CurrentUser?.UserName ?? string.Empty;
            if (!string.IsNullOrEmpty(seller))
            {
                g.DrawString($"البائع: {seller}", font, Brushes.Black, new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width, 20), sfRight);
                yPos += 25;
            }

            g.DrawString($"العميل: {CustomerCombo.Text}", font, Brushes.Black, new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width, 20), sfRight);
            yPos += 35;

            // جدول الأصناف - نحدد أعمدة من اليمين إلى اليسار
            // نحدد عرض الأعمدة بناءً على مساحة الصفحة
            float pageWidth = e.MarginBounds.Width;
            float right = e.MarginBounds.Right;

            float totalWidth = 100f;
            float qtyWidth = 80f;
            float priceWidth = 100f;
            float padding = 10f;
            float serviceWidth = pageWidth - (totalWidth + qtyWidth + priceWidth + padding * 4);
            if (serviceWidth < 100f) serviceWidth = 100f; // حد أدنى

            float xTotal = right - totalWidth;
            float xQty = xTotal - qtyWidth - padding;
            float xPrice = xQty - priceWidth - padding;
            float xService = e.MarginBounds.Left + padding;

            // رؤوس الأعمدة (محاذاة RTL)
            g.DrawString("الخدمة", font, Brushes.Black, new RectangleF(xService, yPos, serviceWidth, 20), sfRight);
            g.DrawString("السعر", font, Brushes.Black, new RectangleF(xPrice, yPos, priceWidth, 20), sfCenter);
            g.DrawString("الكمية", font, Brushes.Black, new RectangleF(xQty, yPos, qtyWidth, 20), sfCenter);
            g.DrawString("الإجمالي", font, Brushes.Black, new RectangleF(xTotal, yPos, totalWidth, 20), sfCenter);
            yPos += 25;
            g.DrawLine(Pens.Black, e.MarginBounds.Left, yPos, e.MarginBounds.Right, yPos);
            yPos += 10;

            foreach (var item in _invoiceItems)
            {
                // Service name aligned to the right within its column to support RTL text
                g.DrawString(item.ServiceName, font, Brushes.Black, new RectangleF(xService, yPos, serviceWidth, 20), sfRight);

                // Price, Quantity, Total
                g.DrawString(item.UnitPrice.ToString("N2"), font, Brushes.Black, new RectangleF(xPrice, yPos, priceWidth, 20), sfCenter);
                g.DrawString(item.Quantity.ToString(), font, Brushes.Black, new RectangleF(xQty, yPos, qtyWidth, 20), sfCenter);
                g.DrawString(item.Total.ToString("N2"), font, Brushes.Black, new RectangleF(xTotal, yPos, totalWidth, 20), sfCenter);
                yPos += 30;

                // إذا قارنا المساحة المتبقية للصفحة
                if (yPos + 100 > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            yPos += 10;
            g.DrawLine(Pens.Black, e.MarginBounds.Left, yPos, e.MarginBounds.Right, yPos);
            yPos += 10;

            // إجمالي الفاتورة في الجانب الأيمن
            g.DrawString($"الدين السابق: {PreviousDebtText.Text}", new Font("Arial", 14, FontStyle.Bold), Brushes.Black, new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width - padding, 30), sfRight);
            yPos += 10;
            yPos += 10;
            g.DrawString($"اجمالي الفاتورة: {TotalAmount.Text}", new Font("Arial", 14, FontStyle.Bold), Brushes.Black, new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width - padding, 30), sfRight);
            yPos += 10;
            yPos += 10;
            g.DrawString($"المبلغ المدفوع: {textBox1.Text}", new Font("Arial", 14, FontStyle.Bold), Brushes.Black, new RectangleF(e.MarginBounds.Left, yPos, e.MarginBounds.Width - padding, 30), sfRight);
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            // احذف العنصر المحدد من الفاتورة قبل الإتمام
            if (DGVItems.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار عنصر للحذف أولاً.");
                return;
            }

            var item = DGVItems.CurrentRow.DataBoundItem as InvoiceItemViewModel;
            if (item == null)
            {
                MessageBox.Show("العنصر المختار غير صالح.");
                return;
            }

            _invoiceItems.Remove(item);
            UpdateTotalInvoiceAmount();
            if (DGVItems.Rows.Count == 0)
            {
                CustomerCombo.Enabled = true;
                numericUpDown2.Enabled = true;
            }
        }

        // ── numericUpDown2: تحديد عميل بالـ ID عند الضغط على Enter ──────
        private void numericUpDown2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            int enteredId = (int)numericUpDown2.Value;
            if (enteredId <= 0) return;

            // البحث عن العميل في قاعدة البيانات
            var customer = _context.Customers.FirstOrDefault(c => c.CustomerId == enteredId);
            if (customer == null)
            {
                MessageBox.Show($"لا يوجد عميل بالرقم {enteredId}.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // تحديد العميل في CustomerCombo بدون تفعيل مزامنة عكسية
            _suppressSync = true;
            CustomerCombo.SelectedValue = customer.CustomerId;
            _suppressSync = false;

            // تحميل البيانات
            this.selectedCustomerId = customer.CustomerId;
            this.catId = null;
            if (Catcombo.SelectedValue != null && int.TryParse(Catcombo.SelectedValue.ToString(), out int cid) && cid != 0)
                this.catId = cid;

            LoadCustomerPreviousDebt(customer.CustomerId);
            LoadCustomerPrices(customer.CustomerId, this.catId);

            e.SuppressKeyPress = true; // منع صوت البيب
        }


    }

}