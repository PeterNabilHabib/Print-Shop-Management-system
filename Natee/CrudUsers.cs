using Microsoft.EntityFrameworkCore;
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
    public partial class CrudUsers : Form
    {
        int selectedUserId = 0;
        public CrudUsers()
        {
            InitializeComponent();
            LoadUsers();
        }
        private void LoadUsers()
        {
            using (var context = new NateeDbContext())
            {
                var users = context.Users.ToList();
                DGVUsers.DataSource = users.Select(u => new { u.UserId, u.FullName, u.Phone, u.UserName, u.PasswordHash, u.UserRole }).ToList();
            }
            if (DGVUsers.Columns.Count > 0)
            {
                DGVUsers.Columns[0].Visible = false; // Hide UserId column
                DGVUsers.Columns[1].HeaderText = "الاسم";
                DGVUsers.Columns[2].HeaderText = "رقم الهاتف";
                DGVUsers.Columns[3].HeaderText = "اسم المستخدم";
                DGVUsers.Columns[4].HeaderText = "كلمة المرور";
                DGVUsers.Columns[5].HeaderText = "دور المستخدم";
            }

        }

        private void DGVUsers_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var selectedUser = DGVUsers.SelectedRows[0];
            selectedUserId = (int)selectedUser.Cells["UserId"].Value;
            NameOfUser.Text = selectedUser.Cells["FullName"].Value.ToString();
            PhoneText.Text = selectedUser.Cells["Phone"].Value.ToString();
            UserNameText.Text = selectedUser.Cells["UserName"].Value.ToString();
            PasswordText.Text = selectedUser.Cells["PasswordHash"].Value.ToString();
            if (selectedUser.Cells["UserRole"].Value.ToString() == "Admin")
            {
                RoleAdmin.Checked = true;
            }
            else
            {
                RoleEmp.Checked = true;
            }
            AddUser.Enabled = false;
        }
        private bool IsExist(string nameYouAdd)
        {
            using (var context = new NateeDbContext())
            {
                if (context.Users.Any(c => c.UserName == nameYouAdd))
                {
                    return true;
                }
                else
                    return false;
            }
        }
        private void AddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameOfUser.Text) || string.IsNullOrWhiteSpace(PhoneText.Text) ||
                string.IsNullOrWhiteSpace(UserNameText.Text) || string.IsNullOrWhiteSpace(PasswordText.Text))
            {
                MessageBox.Show("الرجاء ملء جميع الحقول", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (IsExist(UserNameText.Text))
            {
                MessageBox.Show("اسم المستخدم موجود بالفعل", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var context = new NateeDbContext())
            {
                var newUser = new User
                {
                    FullName = NameOfUser.Text,
                    Phone = PhoneText.Text,
                    UserName = UserNameText.Text,
                    PasswordHash = PasswordText.Text,
                    UserRole = RoleAdmin.Checked ? "Admin" : "Sales"
                };
                context.Users.Add(newUser);
                context.SaveChanges();
                LoadUsers();
                ClearFields();
            }

        }
        private void ClearFields()
        {
            NameOfUser.Clear();
            PhoneText.Clear();
            UserNameText.Clear();
            PasswordText.Clear();
            RoleAdmin.Checked = false;
            RoleEmp.Checked = false;
            AddUser.Enabled = true;
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("الرجاء اختيار مستخدم للتعديل", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(NameOfUser.Text) || string.IsNullOrWhiteSpace(PhoneText.Text) ||
                string.IsNullOrWhiteSpace(UserNameText.Text) || string.IsNullOrWhiteSpace(PasswordText.Text))
            {
                MessageBox.Show("الرجاء ملء جميع الحقول", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var context = new NateeDbContext())
            {
                var userToUpdate = context.Users.Find(selectedUserId);
                if (userToUpdate != null)
                {
                    userToUpdate.FullName = NameOfUser.Text;
                    userToUpdate.Phone = PhoneText.Text;
                    userToUpdate.UserName = UserNameText.Text;
                    userToUpdate.PasswordHash = PasswordText.Text;
                    userToUpdate.UserRole = RoleAdmin.Checked ? "Admin" : "Sales";
                    context.SaveChanges();
                    LoadUsers();
                    ClearFields();
                }
            }

        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("الرجاء اختيار مستخدم للحذف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var confirmResult = MessageBox.Show("هل أنت متأكد من حذف هذا المستخدم؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                using (var context = new NateeDbContext())
                {
                    var userToDelete = context.Users.Find(selectedUserId);
                    if (userToDelete != null)
                    {
                        context.Users.Remove(userToDelete);
                        context.SaveChanges();
                        LoadUsers();
                        ClearFields();
                    }
                }

            }
        }

        private void SearchText_TextChanged(object sender, EventArgs e)
        {

        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            string searchTerm = SearchText.Text.Trim();
            using (var context = new NateeDbContext())
            {
                var filteredUsers = context.Users
                    .Where(u => u.FullName.Contains(searchTerm) || u.UserName.Contains(searchTerm))
                    .ToList();
                DGVUsers.DataSource = filteredUsers.Select(u => new { u.UserId, u.FullName, u.Phone, u.UserName, u.PasswordHash, u.UserRole }).ToList();
            }

        }
    }
}
