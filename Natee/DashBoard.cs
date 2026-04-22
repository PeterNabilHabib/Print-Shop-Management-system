using FontAwesome.Sharp;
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
    public partial class DashBoard : Form
    {
        private bool dragging = false;
        private Point offset;
        private IconButton CurrentBtn;
        private Panel rightBorderBtn;
        private Form CurrentForm;
        public DashBoard()
        {
            InitializeComponent();
            CustomizeSubMenu();
            rightBorderBtn = new Panel();
            rightBorderBtn.Size = new Size(7, 70);
            MainList.Controls.Add(rightBorderBtn);
            this.WindowState = FormWindowState.Maximized;
            panel2.MouseDown += new MouseEventHandler(panel2_MouseDown);
            panel2.MouseMove += new MouseEventHandler(panel2_MouseMove);
            panel2.MouseUp += new MouseEventHandler(panel2_MouseUp);
            RoleBasedAccessControl();
            progressBar1.Visible = false;
            pictureBox1.Cursor = Cursors.Hand;

            // optionally set any UI related to session here if you have controls
        }
        private void RoleBasedAccessControl()
        {
            // Example of role-based access control
            if (Session.CurrentUser.UserRole == "Admin")
            {
                // Admin has access to all features
                ManagementBtn.Enabled = true;
                ReportsBtn.Enabled = true;
            }
            else if (Session.CurrentUser.UserRole == "Employee")
            {
                // Employee has limited access
                ManagementBtn.Enabled = false; // Disable management features for employees
                ReportsBtn.Enabled = true; // Employees can still access reports
            }
            else
            {
                // No role or unknown role, disable all features
                ManagementBtn.Enabled = false;
                ReportsBtn.Enabled = false;
            }
        }
        private void ActiveBtn(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableBtn();
                CurrentBtn = (IconButton)senderBtn;
                CurrentBtn.BackColor = Color.DarkGray;
                CurrentBtn.ForeColor = color;
                CurrentBtn.TextAlign = ContentAlignment.MiddleCenter;
                CurrentBtn.IconColor = color;
                CurrentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                CurrentBtn.ImageAlign = ContentAlignment.MiddleLeft;
                rightBorderBtn.BackColor = color;
                rightBorderBtn.Location = new Point(0, CurrentBtn.Location.Y);
                rightBorderBtn.Visible = true;
                rightBorderBtn.BringToFront();
                label1.Text = CurrentBtn.Text;


            }

        }
        private void ActiveSubBtn(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableSubBtn();
                CurrentBtn = (IconButton)senderBtn;
                CurrentBtn.BackColor = SystemColors.ButtonShadow;
                CurrentBtn.ForeColor = color;
                CurrentBtn.TextAlign = ContentAlignment.MiddleCenter;
                CurrentBtn.IconColor = color;
                CurrentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                CurrentBtn.ImageAlign = ContentAlignment.MiddleLeft;



            }

        }
        private void Reset()
        {
            DisableBtn();
            rightBorderBtn.Visible = false;
            label1.Text = "الرئيسية";


        }
        private void DisableBtn()
        {
            if (CurrentBtn != null)
            {
                CurrentBtn.BackColor = SystemColors.ControlDarkDark;
                CurrentBtn.ForeColor = Color.White;
                CurrentBtn.TextAlign = ContentAlignment.MiddleRight;
                CurrentBtn.IconColor = Color.FromArgb(128, 255, 255);
                CurrentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                CurrentBtn.ImageAlign = ContentAlignment.MiddleRight;
            }

        }
        private void DisableSubBtn()
        {
            if (CurrentBtn != null)
            {
                CurrentBtn.BackColor = SystemColors.ButtonShadow;
                CurrentBtn.ForeColor = Color.White;
                CurrentBtn.TextAlign = ContentAlignment.MiddleRight;
                CurrentBtn.IconColor = Color.FromArgb(128, 255, 255);
                CurrentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                CurrentBtn.ImageAlign = ContentAlignment.MiddleRight;
            }

        }
        public void CustomizeSubMenu()
        {
            panelForReports.Visible = false;
            panelForManage.Visible = false;
        }
        public void HideSubMenu()
        {
            if (panelForManage.Visible == true)
                panelForManage.Visible = false;
            if (panelForReports.Visible == true)
                panelForReports.Visible = false;
        }
        public void ShowSubMenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                HideSubMenu();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = false;
                DisableBtn();
                Reset();
            }



        }
        //private void OpenChildForm(Form ChildForm)
        //{
        //    if (CurrentForm != null)
        //        CurrentForm.Close();
        //    else CurrentForm = ChildForm;
        //    ChildForm.TopLevel = false;
        //    ChildForm.FormBorderStyle = FormBorderStyle.None;
        //    ChildForm.Dock = DockStyle.Fill;
        //    ContentPanle.Controls.Add(ChildForm);
        //    ContentPanle.Tag = ChildForm;
        //    ChildForm.BringToFront();
        //    ChildForm.BackColor = ContentPanle.BackColor;
        //    ChildForm.Show();



        //}
        private async void OpenChildForm(Form childForm)
        {
            // 1. إظهار وتجهيز الـ ProgressBar
            progressBar1.Value = 0;
            progressBar1.Visible = true;

            // 2. محاكاة بداية التحميل (أول 30%)
            progressBar1.Value = 30;

            // 3. إعداد الـ Form ليكون داخل الـ Panel
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // 4. تفريغ الـ Panel من الفورم القديم
            if (ContentPanle.Controls.Count > 0)
                ContentPanle.Controls.Clear();

            // محاكاة تقدم إضافي (60%)
            await Task.Delay(100); // تأخير بسيط جداً ليعطي شعور بالتحميل
            progressBar1.Value = 60;

            // 5. إضافة الفورم الجديد للـ Panel
            ContentPanle.Controls.Add(childForm);
            childForm.Show();

            // 6. اكتمال التحميل (100%)
            progressBar1.Value = 100;

            // 7. إخفاء الـ ProgressBar بعد اكتمال المهمة
            await Task.Delay(200); // انتظر لحظة ليراها المستخدم مكتملة
            progressBar1.Visible = false;
        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None; // Remove the border and title bar
            this.WindowState = FormWindowState.Maximized; // Maximize the window to fill the screen
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MinMax_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void ManagementBtn_Click(object sender, EventArgs e)
        {
            ActiveBtn(sender, Color.Gold);
            ShowSubMenu(panelForManage);

        }
        #region Move Dashboard
        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragging = true;
                offset = new Point(e.X, e.Y);
            }
        }

        private void panel2_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Point currentScreenPos = PointToScreen(e.Location);
                this.Location = new Point(currentScreenPos.X - offset.X, currentScreenPos.Y - offset.Y);
            }

        }

        private void panel2_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }
        #endregion

        private void ReportsBtn_Click(object sender, EventArgs e)
        {
            ActiveBtn(sender, Color.Gold);
            ShowSubMenu(panelForReports);
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            ActiveSubBtn(sender, Color.Gold);
            OpenChildForm(new CrudCategory());
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            ActiveSubBtn(sender, Color.Gold);
            OpenChildForm(new CrudServices());
        }

        private void iconButton6_Click(object sender, EventArgs e)
        {
            ActiveSubBtn(sender, Color.Gold);
            OpenChildForm(new CrudCustomers());
        }

        private void iconButton3_Click(object sender, EventArgs e)
        {
            ActiveBtn(sender, Color.Gold);
            OpenChildForm(new MakeInvoice());
        }

        private void iconButton7_Click(object sender, EventArgs e)
        {
            var ans = MessageBox.Show("هل تريد تسجيل الخروج ؟", "تسجيل خروج", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (ans == DialogResult.Yes)
            {
                // clear session and close dashboard — the login form will be shown again by the caller
                Session.Clear();
                this.Close();
            }
            else
            {
                // do nothing, just return to the dashboard
                return;
            }

        }

        private void iconButton4_Click(object sender, EventArgs e)
        {
            ActiveSubBtn(sender, Color.Gold);
            OpenChildForm(new CrudInvoices());
        }

        private void iconButton5_Click(object sender, EventArgs e)
        {
            ActiveSubBtn(sender, Color.Gold);
            OpenChildForm(new CrudUsers());
        }

        private void iconButton8_Click(object sender, EventArgs e)
        {
            ActiveSubBtn(sender, Color.Gold);
            OpenChildForm(new PaymentsHistoryForm());
        }

        private void iconButton9_Click(object sender, EventArgs e)
        {
            ActiveSubBtn(sender, Color.Gold);
            OpenChildForm(new ProfitReportForm());
        }

        private void iconButton10_Click(object sender, EventArgs e)
        {
            ActiveBtn(sender, Color.Gold);
            OpenChildForm(new PayDebt());
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // 1. إغلاق أي فورم مفتوح وتفريغ الـ Panel
            foreach (Control ctrl in ContentPanle.Controls)
            {
                if (ctrl is Form f) f.Close();
            }
            ContentPanle.Controls.Clear();

            // 2. إعادة إضافة pictureBox2 و progressBar1 لأنهم كانوا جوه الـ Panel
            ContentPanle.Controls.Add(progressBar1);
            ContentPanle.Controls.Add(pictureBox2);

            // 3. إظهار pictureBox2 (الصورة الرئيسية)
            pictureBox2.Visible = true;
            pictureBox2.BringToFront();

            // 4. إعادة ضبط الأزرار والعنوان
            Reset();
            HideSubMenu();
        }
    }
}
