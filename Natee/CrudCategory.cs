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
using WinFormsApp1.ManagerService;

namespace Natee
{
    public partial class CrudCategory : Form
    {
        private NateeDbContext _context = new NateeDbContext();
        int id = 0;
        public CrudCategory()
        {
            InitializeComponent();
            getData();

        }
        private void CrudCategory_Load(object sender, EventArgs e)
        {
           
        }

        private void getData()
        {
            var cat = _context.Categories.Select(c => new { ID = c.CategoryId, Name = c.CategoryName }).ToList();
            DGVCat.DataSource = cat;
            if (DGVCat.Columns.Count > 0)
            {
                DGVCat.Columns["ID"].HeaderText = "م";
                DGVCat.Columns["Name"].HeaderText = "اسم القسم";
            }
        }
        public bool IsExist(string nameYouAdd)
        {
            if (_context.Categories.Any(c => c.CategoryName == nameYouAdd))
            {
                return true;
            }
            else
                return false;
        }
        public void Cleandata()
        {
            NameOfCat.Text = string.Empty;
            SearchText.Text = string.Empty;


        }

        private void AddCat_Click(object sender, EventArgs e)
        {
            if (NameOfCat.Text == null || NameOfCat.Text == "")
            {
                ErrorMessageBox.ErrrorEnterALLRequireData();
            }
            else
            {
                try
                {
                    Category cat = new Category();
                    cat.CategoryName = NameOfCat.Text;
                    _context.Categories.Add(cat);
                    _context.SaveChanges();
                    Cleandata();
                    getData();
                }
                catch (Exception ex)
                {
                    ErrorMessageBox.ErrrorDatabase(ex);
                }
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                ErrorMessageBox.ErrorCustum("اختار القسم الذي تريد تعديله");
            }
            else if (NameOfCat.Text == null || NameOfCat.Text == "")
            {
                ErrorMessageBox.ErrrorEnterALLRequireData();
            }
            else
            {
                var category = _context.Categories.First(c => c.CategoryId == id);
                category.CategoryName = NameOfCat.Text;
                _context.SaveChanges();
                getData();
                Cleandata();
                AddCat.Enabled = true;
            }
        }

        private void DGVCat_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var data = DGVCat.SelectedRows[0];
            NameOfCat.Text = data.Cells["Name"].Value.ToString();
            id = int.Parse(data.Cells["ID"].Value.ToString());
            AddCat.Enabled = false;
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                ErrorMessageBox.ErrorCustum("اختار القسم الذي تريد مسحه");
            }
            else
            {

                var confirm = MessageBox.Show("هل انت متأكد انك تريد مسح القسم؟ ", "اتمام عملية المسح", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        var cate = _context.Categories.First(c => c.CategoryId == id);
                        _context.Categories.Remove(cate);
                        _context.SaveChanges();


                        Cleandata();
                        getData();
                        AddCat.Enabled = true;

                    }
                    catch (Exception ex)
                    {
                        ErrorMessageBox.ErrrorDatabase(ex);
                    }

                }
            }
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            var name = SearchText.Text;

            if (!string.IsNullOrWhiteSpace(name))
            {
                // للتذكير استخدام .AsNoTracking() للتحسين ولتصفيه الداتا داخل ال SQL 
                var filteredCategories = _context.Categories

                    .Where(c => c.CategoryName.Contains(name))
                    .Select(c => new { ID = c.CategoryId, Name = c.CategoryName })
                    .ToList();

                DGVCat.DataSource = filteredCategories;
            }
            else
            {

                getData();
            }
        }

       
    }
}
