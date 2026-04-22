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
using WinFormsApp1.ManagerService;

namespace Natee
{
    public partial class CrudCustomers : Form
    {
        private NateeDbContext _context = new NateeDbContext();
        int id = 0;
        int IdOfService = 0;
        // flag to avoid circular synchronization between combo and numeric control
        private bool _suppressSync = false;

        public CrudCustomers()
        {
            InitializeComponent();
            LoadCustomersData();
            LoadCustomerDataInCombo();
            LoadCopyTargetCombo();
            LoadCategoriesData();
            Catcombo.SelectedIndexChanged += Catcombo_SelectedIndexChanged;
            CustomerCombo.SelectedIndex = -1;

            // handle cell edit to allow inline price editing
            DGVCrudPrices.CellEndEdit += DGVCrudPrices_CellEndEdit;
            DGVCrudPrices.CellBeginEdit += DGVCrudPrices_CellBeginEdit;
        }
        private void LoadCustomersData()
        {
            var customers = _context.Customers.Select(c => new { ID = c.CustomerId, Name = c.Name, Phone = c.Phone }).ToList();
            DGVCustomers.DataSource = null;
            DGVCustomers.DataSource = customers;
            if (DGVCustomers.Columns.Count > 0)
            {
                DGVCustomers.Columns["ID"].HeaderText = "م";
                DGVCustomers.Columns["Name"].HeaderText = "اسم العميل";
                DGVCustomers.Columns["Phone"].HeaderText = "رقم الهاتف";


            }
        }
        private void LoadCustomerPrices(int customerId, int? categoryId = null)
        {
            using (var context = new Natee.Models.NateeDbContext())
            {
                // Load all services (optionally filtered by category) and left-join any customer-specific price
                // show only available (active) services
                var servicesQuery = context.Services.Where(s => s.IsActive == true).AsQueryable();

                if (categoryId.HasValue && categoryId.Value != 0)
                {
                    servicesQuery = servicesQuery.Where(s => s.CategoryId == categoryId.Value);
                }

                var customerPricesForCustomer = context.CustomerPrices.Where(cp => cp.CustomerId == customerId);

                var displayList = servicesQuery
                    .GroupJoin(customerPricesForCustomer,
                        s => s.ServiceId,
                        cp => cp.ServiceId,
                        (s, cps) => new { Service = s, CustPrice = cps.FirstOrDefault() })
                    .Select(x => new
                    {
                        ServiceName = x.Service.ServiceName,
                        // If customer has custom price use it, otherwise show0 (no default price available in Service entity)
                        Price = x.CustPrice != null ? x.CustPrice.CustomPrice : 0,
                        ServiceId = x.Service.ServiceId
                    })
                    .ToList();

                DGVCrudPrices.DataSource = displayList;

                // تنسيق أسماء الأعمدة (اختياري)
                if (DGVCrudPrices.Columns["ServiceName"] != null)
                    DGVCrudPrices.Columns["ServiceName"].HeaderText = "اسم الخدمة";

                if (DGVCrudPrices.Columns["Price"] != null)
                    DGVCrudPrices.Columns["Price"].HeaderText = "السعر";

                // إخفاء الـ ID عشان مش محتاجين نظهره للمستخدم
                if (DGVCrudPrices.Columns["ServiceId"] != null)
                    DGVCrudPrices.Columns["ServiceId"].Visible = false;

                // Configure editing: allow editing only on Price column
                DGVCrudPrices.AllowUserToAddRows = false;
                DGVCrudPrices.AllowUserToDeleteRows = false;
                DGVCrudPrices.EditMode = DataGridViewEditMode.EditOnEnter;
                DGVCrudPrices.ReadOnly = false;

                foreach (DataGridViewColumn col in DGVCrudPrices.Columns)
                {
                    col.ReadOnly = col.Name != "ServicePrice";
                }
            }
        }
        private void LoadCustomerDataInCombo()
        {
            var Customers = _context.Customers.ToList();
            CustomerCombo.DataSource = Customers;
            CustomerCombo.ValueMember = "CustomerId";
            CustomerCombo.DisplayMember = "Name";
        }


        private void LoadCategoriesData()
        {
            var categories = _context.Categories.ToList();

            // إضافة خيار "الكل" برقم 0
            var allItem = new Category { CategoryId = 0, CategoryName = "كل الفئات" };
            var list = new List<Category> { allItem };
            list.AddRange(categories);

            Catcombo.DataSource = list;
            Catcombo.ValueMember = "CategoryId";
            Catcombo.DisplayMember = "CategoryName";
        }

        private void CleanCustomerFields()
        {
            NameOfCustomer.Text = string.Empty;
            PhoneText.Text = string.Empty;
        }
        private void CleanAddServicesFields()
        {
            numericUpDown1.Value = 0;
        }
        private bool IsExist(string nameYouAdd)
        {
            if (_context.Customers.Any(c => c.Name == nameYouAdd))
            {
                return true;
            }
            else
                return false;
        }
        private void AddService_Click(object sender, EventArgs e)
        {
            if (NameOfCustomer.Text == "" || NameOfCustomer.Text == null)
            {
                ErrorMessageBox.ErrrorEnterALLRequireData();
            }
            else if (IsExist(NameOfCustomer.Text))
            {
                ErrorMessageBox.ErrorAllreadyExist();
            }
            else
                try
                {
                    Customer c = new Customer();
                    c.Name = NameOfCustomer.Text;
                    c.Phone = PhoneText.Text;


                    CleanCustomerFields();
                    _context.Customers.Add(c);
                    _context.SaveChanges();
                    LoadCustomersData();
                    LoadCustomerDataInCombo();
                }
                catch (Exception ex)
                {
                    ErrorMessageBox.ErrrorDatabase(ex);
                }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                ErrorMessageBox.ErrorSelectProduct();
            }
            else if (NameOfCustomer.Text == "" || NameOfCustomer.Text == null)
            {
                ErrorMessageBox.ErrrorEnterALLRequireData();
            }
            else
                try
                {
                    var Customer = _context.Customers.FirstOrDefault(c => c.CustomerId == id);
                    Customer.Name = NameOfCustomer.Text;
                    Customer.Phone = PhoneText.Text;
                    _context.SaveChanges();
                    CleanCustomerFields();
                    LoadCustomersData();
                    LoadCustomerDataInCombo();
                    AddCustomer.Enabled = true;
                }
                catch (Exception ex)
                {
                    ErrorMessageBox.ErrrorDatabase(ex);
                }
        }

        private void DGVCustomers_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (DGVCustomers.SelectedRows.Count == 0)
            {
                return;
            }

            var data = DGVCustomers.SelectedRows[0];

            string GetSafeCellValue(string columnName)
            {
                return data.Cells[columnName]?.Value?.ToString() ?? string.Empty;
            }

            if (int.TryParse(GetSafeCellValue("ID"), out int selectedId))
            {
                id = selectedId;
            }

            NameOfCustomer.Text = GetSafeCellValue("Name");
            PhoneText.Text = GetSafeCellValue("Phone");

            AddCustomer.Enabled = false;
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                // 1. التحقق من الاختيار
                ErrorMessageBox.ErrorCustum("اختار العميل الذي تريد مسحه");
            }
            else
            {

                var confirm = MessageBox.Show("هل انت متأكد انك تريد مسح هذا العميل؟ ", "اتمام عملية المسح", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        var customer = _context.Customers.First(c => c.CustomerId == id);

                        _context.Customers.Remove(customer);
                        _context.SaveChanges();


                        CleanCustomerFields();
                        LoadCustomersData();
                        LoadCustomerDataInCombo();
                        AddCustomer.Enabled = true;
                    }
                    catch (Exception ex)
                    {

                        ErrorMessageBox.ErrrorDatabase(ex);
                    }
                }

            }
        }

        #region Crud Services for each Customer 


        private void AddServiceToCustomer_Click(object sender, EventArgs e)
        {
            CustomersPricesServicesViewModel VCustomer = new CustomersPricesServicesViewModel();
            if (CustomerCombo.SelectedValue != null)
            {
                VCustomer.CustomersID = (int)CustomerCombo.SelectedValue;
            }
            else
            {
                ErrorMessageBox.ErrorCustum("الرجاء تحديد اسم العميل ");
                return;

            }

            if (IdOfService == 0)
            {
                ErrorMessageBox.ErrorCustum("الرجاء اختيار خدمة من القائمة أولاً");
                return;
            }

            VCustomer.ServiceID = IdOfService;

            if (numericUpDown1.Value <= 0)
            {
                ErrorMessageBox.ErrorCustum("ادخل قيمة صحيحة");
                return;
            }
            else
            {
                VCustomer.ServicePrice = numericUpDown1.Value;
            }

            bool IsExist = _context.CustomerPrices.Any(Cp => Cp.CustomerId == VCustomer.CustomersID && Cp.ServiceId == VCustomer.ServiceID);
            if (IsExist)
            {
                ErrorMessageBox.ErrorCustum("الخدمة موجودة بالفعل ");
            }
            else try
                {
                    AddServicesToCustomerService.AddNewServicesToCustomer(VCustomer);
                    LoadCustomerPrices(VCustomer.CustomersID);
                }
                catch (Exception ex)
                {
                    ErrorMessageBox.ErrrorDatabase(ex);
                }
        }

        private void CustomerCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomerCombo.SelectedValue == null)
            {
                DGVCrudPrices.DataSource = null;
                return;
            }
            if (!int.TryParse(CustomerCombo.SelectedValue.ToString(), out int selectedCustomerId)) return;

            int? catId = null;
            if (Catcombo.SelectedValue != null && int.TryParse(Catcombo.SelectedValue.ToString(), out int cid) && cid != 0)
                catId = cid;

            // synchronize numeric control with selected customer ID without triggering reverse action
            if (!_suppressSync)
            {
                try
                {
                    _suppressSync = true;
                    // try to set IDCust (numeric up-down) if present on form
                    if (this.Controls.Find("IDCust", true).FirstOrDefault() is NumericUpDown nud)
                    {
                        // ensure value is within bounds
                        if (selectedCustomerId < nud.Minimum) nud.Value = nud.Minimum;
                        else if (selectedCustomerId > nud.Maximum) nud.Value = nud.Maximum;
                        else nud.Value = selectedCustomerId;
                    }
                }
                catch { }
                finally { _suppressSync = false; }
            }

            LoadPreviousDeptit(selectedCustomerId);
            LoadCustomerPrices(selectedCustomerId, catId);
        }
        private void LoadPreviousDeptit(int customerId)
        {
            var previousDebit = PreviousDebtService.LoadCustomerPreviousDebt(customerId);
            PreviousDebtText.Text = previousDebit.ToString("F2");
            if (previousDebit > 0)
            {
                PreviousDebtText.ForeColor = Color.Red; // ديون
            }
            else
            {
                PreviousDebtText.Text = "لا يوجد دين سابق";
                PreviousDebtText.ForeColor = Color.Black; // لا يوجد دين ولا رصيد
            }
        }

        private void Catcombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Catcombo.SelectedValue == null) return;
            if (!int.TryParse(Catcombo.SelectedValue.ToString(), out int catId)) return;

            // عدّل قائمة الخدمات حسب الفئة


            // إذا كان عميل محدد: حدّث جدول الأسعار لِعرض خدمات تلك الفئة فقط
            if (CustomerCombo.SelectedValue != null && int.TryParse(CustomerCombo.SelectedValue.ToString(), out int custId))
            {
                LoadCustomerPrices(custId, catId);
            }
        }
        #endregion

        private void DGVCrudPrices_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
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

            // Set numericUpDown value from the price column if possible
            var priceText = GetSafeCellValue("ServiceId");
            if (decimal.TryParse(priceText, out decimal parsedPrice))
            {
                try
                {
                    if (parsedPrice < numericUpDown1.Minimum) parsedPrice = numericUpDown1.Minimum;
                    if (parsedPrice > numericUpDown1.Maximum) parsedPrice = numericUpDown1.Maximum;
                    numericUpDown1.Value = parsedPrice;
                }
                catch
                {
                    numericUpDown1.Value = numericUpDown1.Minimum;
                }
            }
            else
            {
                numericUpDown1.Value = numericUpDown1.Minimum;
            }

            //AddServiceToCustomer.Enabled = false;
            CustomerCombo.Enabled = false;
        }
        private void disableEditMode()
        {
            if (CustomerCombo.Enabled == true)
            {
                CustomerCombo.Enabled = false;

            }
            else
            {
                CustomerCombo.Enabled = true;

            }

        }
        private void iconButton1_Click(object sender, EventArgs e)
        {
            // Update customer-service price (create if missing)
            if (CustomerCombo.SelectedValue == null)
            {
                ErrorMessageBox.ErrorCustum("الرجاء تحديد العميل أولاً");
                return;
            }

            if (IdOfService == 0)
            {
                ErrorMessageBox.ErrorSelectProduct();
                return;
            }

            if (numericUpDown1.Value <= 0)
            {
                ErrorMessageBox.ErrorCustum("ادخل سعر صحيح");
                return;
            }

            try
            {
                int customerId = (int)CustomerCombo.SelectedValue;
                int serviceId = IdOfService;
                decimal price = numericUpDown1.Value;

                var cp = _context.CustomerPrices.FirstOrDefault(x => x.CustomerId == customerId && x.ServiceId == serviceId);
                if (cp != null)
                {
                    cp.CustomPrice = price;
                    _context.SaveChanges();
                }
                else
                {
                    var newCp = new CustomerPrice
                    {
                        CustomerId = customerId,
                        ServiceId = serviceId,
                        CustomPrice = price
                    };
                    _context.CustomerPrices.Add(newCp);
                    _context.SaveChanges();
                }

                LoadCustomerPrices(customerId);
                CleanAddServicesFields();
                disableEditMode();
            }
            catch (Exception ex)
            {
                ErrorMessageBox.ErrrorDatabase(ex);
            }
        }

        // Save inline edits in the Price cell
        private void DGVCrudPrices_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Only process Price column edits
                var col = DGVCrudPrices.Columns[e.ColumnIndex];
                if (col == null || col.Name != "Price") return;

                if (CustomerCombo.SelectedValue == null) return;
                if (!int.TryParse(CustomerCombo.SelectedValue.ToString(), out int customerId)) return;

                var row = DGVCrudPrices.Rows[e.RowIndex];
                var serviceIdObj = row.Cells["ServiceId"]?.Value;
                if (serviceIdObj == null) return;

                if (!int.TryParse(serviceIdObj.ToString(), out int serviceId)) return;

                var newValObj = row.Cells["Price"]?.Value;
                if (newValObj == null) return;

                if (!decimal.TryParse(newValObj.ToString(), out decimal newPrice))
                {
                    MessageBox.Show("القيمة المدخلة غير صحيحة.");
                    // revert by reloading
                    LoadCustomerPrices(customerId);
                    return;
                }

                // update or create customer price
                var cp = _context.CustomerPrices.FirstOrDefault(x => x.CustomerId == customerId && x.ServiceId == serviceId);
                if (cp != null)
                {
                    cp.CustomPrice = newPrice;
                    _context.SaveChanges();
                }
                else
                {
                    var newCp = new CustomerPrice { CustomerId = customerId, ServiceId = serviceId, CustomPrice = newPrice };
                    _context.CustomerPrices.Add(newCp);
                    _context.SaveChanges();
                }

                // reload to reflect any changes and ensure formatting
                LoadCustomerPrices(customerId);
            }
            catch (Exception ex)
            {
                ErrorMessageBox.ErrrorDatabase(ex);
            }
        }

        private void DGVCrudPrices_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            var col = DGVCrudPrices.Columns[e.ColumnIndex];
            if (col == null || col.Name != "Price")
                e.Cancel = true;
        }



        private void iconButton2_Click(object sender, EventArgs e)
        {
            if (CustomerCombo.SelectedValue == null)
            {
                ErrorMessageBox.ErrorCustum("الرجاء تحديد اسم العميل ");
            }
            else
            {
                if (PreviousDebtText.Text == "لا يوجد دين سابق")
                {
                    ErrorMessageBox.ErrorCustum("لا يوجد ديون علي هذا العميل");
                }
                else
                {
                    var customer = CustomerCombo.SelectedItem as Customer;
                    if (customer == null || string.IsNullOrWhiteSpace(customer.Phone))
                    {
                        MessageBox.Show("الرجاء تحديد عميل يحتوي على رقم هاتف صالح.");
                        return;
                    }

                    // Normalize phone: remove leading0 if present (Egyptian numbers often start with0)
                    var rawNumber = customer.Phone.Trim();

                    // Ensure country code +2 is present
                    var number = rawNumber.StartsWith("+2") ? rawNumber : "+2" + rawNumber;

                    var message = $"برجاء تسديد مبلغ \n {PreviousDebtText.Text:N2} ج.م \n مستحقات \n مع تحيات ادارة معمل الماجك \n هذة رسالة موجهة من النظام ";
                    var encodedMessage = Uri.EscapeDataString(message);

                    var url = $"https://api.whatsapp.com/send?phone={number}&text={encodedMessage}";

                    try
                    {
                        var psi = new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = url,
                            UseShellExecute = true
                        };
                        System.Diagnostics.Process.Start(psi);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Could not open WhatsApp: {ex.Message}");
                    }

                }
            }

        }

        private void LoadCopyTargetCombo()
        {
            var customers = _context.Customers.ToList();
            comboBox1.DataSource = customers;
            comboBox1.ValueMember = "CustomerId";
            comboBox1.DisplayMember = "Name";
            comboBox1.SelectedIndex = -1;
        }

        private void iconButton3_Click(object sender, EventArgs e)
        {
            // التحقق من اختيار العميل المصدر
            if (CustomerCombo.SelectedValue == null)
            {
                ErrorMessageBox.ErrorCustum("الرجاء تحديد العميل المصدر من القائمة العلوية أولاً.");
                return;
            }

            // التحقق من اختيار العميل الهدف
            if (comboBox1.SelectedValue == null)
            {
                ErrorMessageBox.ErrorCustum("الرجاء تحديد العميل الذي تريد النسخ إليه.");
                return;
            }

            if (!int.TryParse(CustomerCombo.SelectedValue.ToString(), out int sourceId)) return;
            if (!int.TryParse(comboBox1.SelectedValue.ToString(), out int targetId)) return;

            // منع النسخ على نفس العميل
            if (sourceId == targetId)
            {
                ErrorMessageBox.ErrorCustum("لا يمكن النسخ من عميل إلى نفسه.");
                return;
            }

            // تأكيد العملية
            var sourceName = CustomerCombo.Text;
            var targetName = comboBox1.Text;
            var confirm = MessageBox.Show(
                $"سيتم نسخ جميع أسعار الخدمات من:\n\"{sourceName}\"\nإلى:\n\"{targetName}\"\n\nالأسعار الموجودة مسبقاً للعميل الهدف ستُستبدل.\nهل تريد المتابعة؟",
                "تأكيد النسخ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var context = new NateeDbContext())
                {
                    // جلب كل أسعار العميل المصدر
                    var sourcePrices = context.CustomerPrices
                        .Where(cp => cp.CustomerId == sourceId)
                        .ToList();

                    if (sourcePrices.Count == 0)
                    {
                        ErrorMessageBox.ErrorCustum("العميل المصدر لا يملك أي أسعار خدمات مخصصة للنسخ.");
                        return;
                    }

                    // جلب الأسعار الموجودة للعميل الهدف
                    var targetPrices = context.CustomerPrices
                        .Where(cp => cp.CustomerId == targetId)
                        .ToList();

                    foreach (var sourcePrice in sourcePrices)
                    {
                        var existing = targetPrices.FirstOrDefault(tp => tp.ServiceId == sourcePrice.ServiceId);
                        if (existing != null)
                        {
                            // تحديث السعر الموجود
                            existing.CustomPrice = sourcePrice.CustomPrice;
                        }
                        else
                        {
                            // إضافة سعر جديد
                            context.CustomerPrices.Add(new CustomerPrice
                            {
                                CustomerId = targetId,
                                ServiceId = sourcePrice.ServiceId,
                                CustomPrice = sourcePrice.CustomPrice
                            });
                        }
                    }

                    context.SaveChanges();
                }

                MessageBox.Show(
                    $"تم نسخ الأسعار بنجاح إلى العميل \"{targetName}\".",
                    "نجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // تحديث جدول الأسعار لو كان العميل الهدف هو المحدد حالياً في CustomerCombo
                if (int.TryParse(CustomerCombo.SelectedValue?.ToString(), out int currentId) && currentId == targetId)
                {
                    LoadCustomerPrices(targetId);
                }
            }
            catch (Exception ex)
            {
                ErrorMessageBox.ErrrorDatabase(ex);
            }
        }

        private void IDCust_ValueChanged(object sender, EventArgs e)
        {

        }

        private void IDCust_KeyDown(object sender, KeyEventArgs e)
        {
            // select customer by entered ID when user presses Enter
            if (e.KeyCode != Keys.Enter) return;

            if (_suppressSync) return;

            if (!(sender is NumericUpDown nud))
            {
                // try to find the control by name as fallback
                nud = this.Controls.Find("IDCust", true).FirstOrDefault() as NumericUpDown;
                if (nud == null) return;
            }

            int enteredId = (int)nud.Value;
            if (enteredId <= 0) return;

            var customer = _context.Customers.FirstOrDefault(c => c.CustomerId == enteredId);
            if (customer == null)
            {
                MessageBox.Show($"لا يوجد عميل بالرقم {enteredId}.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _suppressSync = true;
                CustomerCombo.SelectedValue = customer.CustomerId;
            }
            catch { }
            finally
            {
                _suppressSync = false;
            }

            // load data for selected customer (same logic as combo change)
            int? catId = null;
            if (Catcombo.SelectedValue != null && int.TryParse(Catcombo.SelectedValue.ToString(), out int cid) && cid != 0)
                catId = cid;

            LoadPreviousDeptit(customer.CustomerId);
            LoadCustomerPrices(customer.CustomerId, catId);

            e.SuppressKeyPress = true; // prevent beep
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {

        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            using (var _context = new NateeDbContext())
            {
                var name = SearchText.Text;

                if (!string.IsNullOrWhiteSpace(name))
                {
                    // للتذكير استخدام .AsNoTracking() للتحسين ولتصفيه الداتا داخل ال SQL 
                    var filteredCategories = _context.Customers

                        .Where(c => c.Name.Contains(name))
                        .Select(c => new { ID = c.Name, Name = c.Phone })
                        .ToList();

                    DGVCustomers.DataSource = filteredCategories;
                }
                else
                {

                    LoadCustomersData();
                }
            }
        }
    }
}