using Natee.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.ManagerService;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Natee
{
    public partial class CrudServices : Form
    {
        int id = 0;
        NateeDbContext _context = new NateeDbContext();
        // flag to prevent circular sync between CustomerCombo and numericUpDown2
        private bool _suppressSync = false;

        public CrudServices()
        {
            InitializeComponent();
            UpdateDataGridView();
            LoadCategories();

            // wire-up optional customer controls if they exist on the form (lookup by name to avoid compile errors)
            try
            {
                var customerCombo = FindControl<ComboBox>("CustomerCombo");
                if (customerCombo != null)
                {
                    customerCombo.SelectedIndexChanged += CustomerCombo_SelectedIndexChanged;
                    customerCombo.SelectedIndex = -1;
                }

                var nud = FindControl<NumericUpDown>("numericUpDown2");
                if (nud != null)
                {
                    nud.KeyDown += numericUpDown2_KeyDown;
                }
            }
            catch
            {
                // ignore if controls are not present on this form
            }
        }

        // helper: find control recursively by name
        private T FindControl<T>(string name) where T : Control
        {
            var ctrls = this.Controls.Find(name, true);
            if (ctrls.Length > 0)
                return ctrls[0] as T;
            return null;
        }

        private void LoadCategories()
        {
            var categories = _context.Categories.ToList();

            Cats.DataSource = categories;
            Cats.ValueMember = "CategoryId";
            Cats.DisplayMember = "CategoryName";

        }
        private void UpdateDataGridView()
        {
            var servs = _context.Services.Select(s => new { ID = s.ServiceId, Name = s.ServiceName, Descrption = s.Description, IDofCategory = s.Category.CategoryName, IsAvailable = s.IsActive }).ToList();
            DGVServices.DataSource = null;
            DGVServices.DataSource = servs;
            if (DGVServices.Columns.Count > 0)
            {
                DGVServices.Columns["ID"].HeaderText = "م";
                DGVServices.Columns["Name"].HeaderText = "اسم الخدمة";
                DGVServices.Columns["Descrption"].HeaderText = "وصف الخدمة";
                DGVServices.Columns["IDofCategory"].HeaderText = "اسم القسم";
                DGVServices.Columns["IsAvailable"].HeaderText = "متاح";
            }
        }
        private void Clean()
        {
            NameOfService.Text = string.Empty;
            DescText.Text = string.Empty;
            TrueSelect.Checked = false;
            FalseSelect.Checked = false;

        }
        private bool IsExist(string nameYouAdd)
        {
            if (_context.Services.Any(s => s.ServiceName == nameYouAdd))
            {
                return true;
            }
            else
                return false;
        }

        private void AddService_Click(object sender, EventArgs e)
        {
            if (NameOfService.Text == "" || NameOfService.Text == null)
            {
                ErrorMessageBox.ErrrorEnterALLRequireData();
            }
            else if (IsExist(NameOfService.Text))
            {
                ErrorMessageBox.ErrorAllreadyExist();
            }
            else
                try
                {
                    Service s = new Service();
                    s.ServiceName = NameOfService.Text;
                    s.Description = DescText.Text;
                    if (TrueSelect.Checked == true)
                    {
                        s.IsActive = true;
                    }
                    else
                    {
                        s.IsActive = false;
                    }


                    if (Cats.SelectedValue != null)
                    {
                        s.CategoryId = (int)Cats.SelectedValue;
                    }
                    else
                    {
                        ErrorMessageBox.ErrorCustum("الرجاء تحديد فئة المنتج.");
                        return;
                    }
                    Clean();
                    _context.Services.Add(s);
                    _context.SaveChanges();
                    UpdateDataGridView();
                }
                catch (Exception ex)
                {
                    ErrorMessageBox.ErrrorDatabase(ex);
                }
        }

        private void DGVServices_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (DGVServices.SelectedRows.Count == 0)
            {
                return;
            }

            var data = DGVServices.SelectedRows[0];

            string GetSafeCellValue(string columnName)
            {
                return data.Cells[columnName]?.Value?.ToString() ?? string.Empty;
            }

            if (int.TryParse(GetSafeCellValue("ID"), out int selectedId))
            {
                id = selectedId;
            }

            NameOfService.Text = GetSafeCellValue("Name");
            DescText.Text = GetSafeCellValue("Descrption");
            if (GetSafeCellValue("IsAvailable").ToLower() == "true") { TrueSelect.Checked = true; }
            else { FalseSelect.Checked = true; }
            if (int.TryParse(GetSafeCellValue("IDofCategory"), out int categoryId))
            {
                Cats.SelectedValue = categoryId;
            }
            AddService.Enabled = false;
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                ErrorMessageBox.ErrorSelectProduct();
            }
            else if (NameOfService.Text == "" || NameOfService.Text == null)
            {
                ErrorMessageBox.ErrrorEnterALLRequireData();
            }
            else
                try
                {
                    var serve = _context.Services.FirstOrDefault(s => s.ServiceId == id);
                    serve.ServiceName = NameOfService.Text;
                    serve.Description = DescText.Text;
                    serve.CategoryId = (int)Cats.SelectedValue;
                    if (TrueSelect.Checked)
                    {
                        serve.IsActive = true;

                    }
                    else { serve.IsActive = false; }
                    _context.SaveChanges();
                    Clean();
                    UpdateDataGridView();
                    AddService.Enabled = true;
                }
                catch (Exception ex)
                {
                    ErrorMessageBox.ErrrorDatabase(ex);
                }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                // 1. التحقق من الاختيار
                ErrorMessageBox.ErrorCustum("اختار الخدمة التي تريد مسحها");
            }
            else
            {

                var confirm = MessageBox.Show("هل انت متأكد انك تريد مسح هذا الخدمة؟ ", "اتمام عملية المسح", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        var serve = _context.Services.First(s => s.ServiceId == id);

                        _context.Services.Remove(serve);
                        _context.SaveChanges();


                        Clean();
                        UpdateDataGridView();
                        AddService.Enabled = true;
                    }
                    catch (Exception ex)
                    {

                        ErrorMessageBox.ErrrorDatabase(ex);
                    }
                }

            }
        }

        // Search removed: keep button handler as a no-op that refreshes the grid
        private void SearchBtn_Click(object sender, EventArgs e)
        {
            // Search function removed as requested — simply refresh the services list
            UpdateDataGridView();
        }

        // If a CustomerCombo exists on this form, selecting a customer will set numericUpDown2 to the customer's ID
        // and refresh the displayed data using the same logic (UpdateDataGridView)
        private void CustomerCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ComboBox combo = sender as ComboBox ?? FindControl<ComboBox>("CustomerCombo");
                if (combo == null)
                {
                    UpdateDataGridView();
                    return;
                }

                if (combo.SelectedValue == null)
                {
                    UpdateDataGridView();
                    return;
                }

                if (!int.TryParse(combo.SelectedValue.ToString(), out int selectedCustomerId))
                {
                    UpdateDataGridView();
                    return;
                }

                if (!_suppressSync)
                {
                    _suppressSync = true;
                    var nud = FindControl<NumericUpDown>("numericUpDown2");
                    if (nud != null)
                    {
                        try { nud.Value = selectedCustomerId; } catch { }
                    }
                    _suppressSync = false;
                }

                // Reuse existing display logic — currently shows services list
                UpdateDataGridView();
            }
            catch
            {
                // ignore any runtime errors related to missing controls
            }
        }

        // When user types an ID into numericUpDown2 and presses Enter, select the corresponding customer in CustomerCombo
        // and refresh the displayed data
        private void numericUpDown2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            if (_suppressSync) return;

            NumericUpDown nud = sender as NumericUpDown ?? FindControl<NumericUpDown>("numericUpDown2");
            if (nud == null) return;

            int enteredId = (int)nud.Value;
            if (enteredId <= 0) return;

            var customer = _context.Customers.FirstOrDefault(c => c.CustomerId == enteredId);
            if (customer == null)
            {
                MessageBox.Show($"لا يوجد عميل بالرقم {enteredId}.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _suppressSync = true;
            try
            {
                var combo = FindControl<ComboBox>("CustomerCombo");
                if (combo != null)
                {
                    try { combo.SelectedValue = customer.CustomerId; } catch { }
                }
            }
            catch { }
            _suppressSync = false;

            // Refresh displayed data using same logic
            UpdateDataGridView();

            e.SuppressKeyPress = true; // prevent beep
        }
    }
}
