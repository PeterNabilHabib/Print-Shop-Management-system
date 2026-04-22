namespace Natee
{
    partial class DashBoard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashBoard));
            Exit = new FontAwesome.Sharp.IconButton();
            MainList = new Panel();
            iconButton7 = new FontAwesome.Sharp.IconButton();
            iconButton10 = new FontAwesome.Sharp.IconButton();
            iconButton3 = new FontAwesome.Sharp.IconButton();
            panelForReports = new Panel();
            iconButton9 = new FontAwesome.Sharp.IconButton();
            iconButton8 = new FontAwesome.Sharp.IconButton();
            iconButton4 = new FontAwesome.Sharp.IconButton();
            ReportsBtn = new FontAwesome.Sharp.IconButton();
            panelForManage = new Panel();
            iconButton5 = new FontAwesome.Sharp.IconButton();
            iconButton6 = new FontAwesome.Sharp.IconButton();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            ManagementBtn = new FontAwesome.Sharp.IconButton();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            MinMax = new FontAwesome.Sharp.IconButton();
            label1 = new Label();
            ContentPanle = new Panel();
            progressBar1 = new ProgressBar();
            pictureBox2 = new PictureBox();
            MainList.SuspendLayout();
            panelForReports.SuspendLayout();
            panelForManage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ContentPanle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // Exit
            // 
            Exit.BackColor = Color.Red;
            Exit.FlatAppearance.BorderSize = 0;
            Exit.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 0, 0);
            Exit.FlatAppearance.MouseOverBackColor = Color.Red;
            Exit.FlatStyle = FlatStyle.Flat;
            Exit.IconChar = FontAwesome.Sharp.IconChar.X;
            Exit.IconColor = Color.White;
            Exit.IconFont = FontAwesome.Sharp.IconFont.Solid;
            Exit.IconSize = 20;
            Exit.Location = new Point(6, 7);
            Exit.Name = "Exit";
            Exit.Size = new Size(20, 20);
            Exit.TabIndex = 2;
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += Exit_Click;
            // 
            // MainList
            // 
            MainList.AutoScroll = true;
            MainList.BackColor = Color.FromArgb(64, 64, 64);
            MainList.BorderStyle = BorderStyle.Fixed3D;
            MainList.Controls.Add(iconButton7);
            MainList.Controls.Add(iconButton10);
            MainList.Controls.Add(iconButton3);
            MainList.Controls.Add(panelForReports);
            MainList.Controls.Add(ReportsBtn);
            MainList.Controls.Add(panelForManage);
            MainList.Controls.Add(ManagementBtn);
            MainList.Controls.Add(pictureBox1);
            MainList.Dock = DockStyle.Right;
            MainList.Location = new Point(600, 0);
            MainList.Name = "MainList";
            MainList.Size = new Size(200, 450);
            MainList.TabIndex = 3;
            // 
            // iconButton7
            // 
            iconButton7.BackColor = Color.FromArgb(64, 0, 0);
            iconButton7.Dock = DockStyle.Bottom;
            iconButton7.FlatAppearance.BorderSize = 0;
            iconButton7.FlatAppearance.MouseDownBackColor = Color.Red;
            iconButton7.FlatAppearance.MouseOverBackColor = Color.LightCoral;
            iconButton7.FlatStyle = FlatStyle.Flat;
            iconButton7.Font = new Font("Changa Medium", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconButton7.ForeColor = Color.White;
            iconButton7.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            iconButton7.IconColor = Color.White;
            iconButton7.IconFont = FontAwesome.Sharp.IconFont.Solid;
            iconButton7.IconSize = 30;
            iconButton7.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton7.Location = new Point(0, 765);
            iconButton7.Name = "iconButton7";
            iconButton7.Size = new Size(179, 50);
            iconButton7.TabIndex = 5;
            iconButton7.Text = "تسجيل خروج";
            iconButton7.TextAlign = ContentAlignment.MiddleRight;
            iconButton7.UseVisualStyleBackColor = false;
            iconButton7.Click += iconButton7_Click;
            // 
            // iconButton10
            // 
            iconButton10.BackColor = SystemColors.ControlDarkDark;
            iconButton10.Dock = DockStyle.Top;
            iconButton10.Font = new Font("Changa", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconButton10.ForeColor = Color.White;
            iconButton10.IconChar = FontAwesome.Sharp.IconChar.Receipt;
            iconButton10.IconColor = Color.FromArgb(128, 255, 255);
            iconButton10.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton10.IconSize = 45;
            iconButton10.ImageAlign = ContentAlignment.MiddleRight;
            iconButton10.Location = new Point(0, 694);
            iconButton10.Name = "iconButton10";
            iconButton10.Padding = new Padding(2, 0, 0, 0);
            iconButton10.Size = new Size(179, 71);
            iconButton10.TabIndex = 7;
            iconButton10.Text = "عملية تسديد";
            iconButton10.TextAlign = ContentAlignment.MiddleRight;
            iconButton10.TextImageRelation = TextImageRelation.TextBeforeImage;
            iconButton10.UseVisualStyleBackColor = false;
            iconButton10.Click += iconButton10_Click;
            // 
            // iconButton3
            // 
            iconButton3.BackColor = SystemColors.ControlDarkDark;
            iconButton3.Dock = DockStyle.Top;
            iconButton3.Font = new Font("Changa", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconButton3.ForeColor = Color.White;
            iconButton3.IconChar = FontAwesome.Sharp.IconChar.Receipt;
            iconButton3.IconColor = Color.FromArgb(128, 255, 255);
            iconButton3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton3.IconSize = 45;
            iconButton3.ImageAlign = ContentAlignment.MiddleRight;
            iconButton3.Location = new Point(0, 623);
            iconButton3.Name = "iconButton3";
            iconButton3.Padding = new Padding(2, 0, 0, 0);
            iconButton3.Size = new Size(179, 71);
            iconButton3.TabIndex = 6;
            iconButton3.Text = "عملية بيع";
            iconButton3.TextAlign = ContentAlignment.MiddleRight;
            iconButton3.TextImageRelation = TextImageRelation.TextBeforeImage;
            iconButton3.UseVisualStyleBackColor = false;
            iconButton3.Click += iconButton3_Click;
            // 
            // panelForReports
            // 
            panelForReports.AutoScroll = true;
            panelForReports.Controls.Add(iconButton9);
            panelForReports.Controls.Add(iconButton8);
            panelForReports.Controls.Add(iconButton4);
            panelForReports.Dock = DockStyle.Top;
            panelForReports.Location = new Point(0, 461);
            panelForReports.Name = "panelForReports";
            panelForReports.Size = new Size(179, 162);
            panelForReports.TabIndex = 5;
            // 
            // iconButton9
            // 
            iconButton9.BackColor = SystemColors.ButtonShadow;
            iconButton9.Dock = DockStyle.Top;
            iconButton9.Font = new Font("Changa", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconButton9.ForeColor = Color.White;
            iconButton9.IconChar = FontAwesome.Sharp.IconChar.Book;
            iconButton9.IconColor = Color.FromArgb(128, 255, 255);
            iconButton9.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton9.IconSize = 35;
            iconButton9.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton9.Location = new Point(0, 142);
            iconButton9.Name = "iconButton9";
            iconButton9.Padding = new Padding(2, 0, 0, 0);
            iconButton9.Size = new Size(162, 71);
            iconButton9.TabIndex = 8;
            iconButton9.Text = "اليومية ";
            iconButton9.TextAlign = ContentAlignment.MiddleRight;
            iconButton9.UseVisualStyleBackColor = false;
            iconButton9.Click += iconButton9_Click;
            // 
            // iconButton8
            // 
            iconButton8.BackColor = SystemColors.ButtonShadow;
            iconButton8.Dock = DockStyle.Top;
            iconButton8.Font = new Font("Changa", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconButton8.ForeColor = Color.White;
            iconButton8.IconChar = FontAwesome.Sharp.IconChar.Book;
            iconButton8.IconColor = Color.FromArgb(128, 255, 255);
            iconButton8.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton8.IconSize = 35;
            iconButton8.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton8.Location = new Point(0, 71);
            iconButton8.Name = "iconButton8";
            iconButton8.Padding = new Padding(2, 0, 0, 0);
            iconButton8.Size = new Size(162, 71);
            iconButton8.TabIndex = 7;
            iconButton8.Text = "سجل المدفوعات";
            iconButton8.TextAlign = ContentAlignment.MiddleRight;
            iconButton8.UseVisualStyleBackColor = false;
            iconButton8.Click += iconButton8_Click;
            // 
            // iconButton4
            // 
            iconButton4.BackColor = SystemColors.ButtonShadow;
            iconButton4.Dock = DockStyle.Top;
            iconButton4.Font = new Font("Changa", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconButton4.ForeColor = Color.White;
            iconButton4.IconChar = FontAwesome.Sharp.IconChar.Book;
            iconButton4.IconColor = Color.FromArgb(128, 255, 255);
            iconButton4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton4.IconSize = 35;
            iconButton4.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton4.Location = new Point(0, 0);
            iconButton4.Name = "iconButton4";
            iconButton4.Padding = new Padding(2, 0, 0, 0);
            iconButton4.Size = new Size(162, 71);
            iconButton4.TabIndex = 6;
            iconButton4.Text = "فواتير";
            iconButton4.TextAlign = ContentAlignment.MiddleRight;
            iconButton4.UseVisualStyleBackColor = false;
            iconButton4.Click += iconButton4_Click;
            // 
            // ReportsBtn
            // 
            ReportsBtn.BackColor = SystemColors.ControlDarkDark;
            ReportsBtn.Dock = DockStyle.Top;
            ReportsBtn.Font = new Font("Changa", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ReportsBtn.ForeColor = Color.White;
            ReportsBtn.IconChar = FontAwesome.Sharp.IconChar.Server;
            ReportsBtn.IconColor = Color.FromArgb(128, 255, 255);
            ReportsBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ReportsBtn.IconSize = 45;
            ReportsBtn.ImageAlign = ContentAlignment.MiddleRight;
            ReportsBtn.Location = new Point(0, 390);
            ReportsBtn.Name = "ReportsBtn";
            ReportsBtn.Padding = new Padding(2, 0, 0, 0);
            ReportsBtn.Size = new Size(179, 71);
            ReportsBtn.TabIndex = 4;
            ReportsBtn.Text = "تقارير";
            ReportsBtn.TextAlign = ContentAlignment.MiddleRight;
            ReportsBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            ReportsBtn.UseVisualStyleBackColor = false;
            ReportsBtn.Click += ReportsBtn_Click;
            // 
            // panelForManage
            // 
            panelForManage.AutoScroll = true;
            panelForManage.Controls.Add(iconButton5);
            panelForManage.Controls.Add(iconButton6);
            panelForManage.Controls.Add(iconButton1);
            panelForManage.Controls.Add(iconButton2);
            panelForManage.Dock = DockStyle.Top;
            panelForManage.Location = new Point(0, 227);
            panelForManage.Name = "panelForManage";
            panelForManage.Size = new Size(179, 163);
            panelForManage.TabIndex = 3;
            // 
            // iconButton5
            // 
            iconButton5.BackColor = SystemColors.ButtonShadow;
            iconButton5.Dock = DockStyle.Top;
            iconButton5.FlatStyle = FlatStyle.Flat;
            iconButton5.Font = new Font("Changa Medium", 11.249999F, FontStyle.Bold);
            iconButton5.ForeColor = Color.White;
            iconButton5.IconChar = FontAwesome.Sharp.IconChar.PlusMinus;
            iconButton5.IconColor = Color.FromArgb(128, 255, 255);
            iconButton5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton5.IconSize = 45;
            iconButton5.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton5.Location = new Point(0, 213);
            iconButton5.Margin = new Padding(5, 5, 3, 3);
            iconButton5.Name = "iconButton5";
            iconButton5.Padding = new Padding(2, 0, 0, 0);
            iconButton5.Size = new Size(162, 71);
            iconButton5.TabIndex = 7;
            iconButton5.Text = "إدارة المستخدمين";
            iconButton5.TextAlign = ContentAlignment.MiddleRight;
            iconButton5.UseVisualStyleBackColor = false;
            iconButton5.Click += iconButton5_Click;
            // 
            // iconButton6
            // 
            iconButton6.BackColor = SystemColors.ButtonShadow;
            iconButton6.Dock = DockStyle.Top;
            iconButton6.FlatStyle = FlatStyle.Flat;
            iconButton6.Font = new Font("Changa Medium", 11.249999F, FontStyle.Bold);
            iconButton6.ForeColor = Color.White;
            iconButton6.IconChar = FontAwesome.Sharp.IconChar.PlusMinus;
            iconButton6.IconColor = Color.FromArgb(128, 255, 255);
            iconButton6.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton6.IconSize = 45;
            iconButton6.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton6.Location = new Point(0, 142);
            iconButton6.Margin = new Padding(5, 5, 3, 3);
            iconButton6.Name = "iconButton6";
            iconButton6.Padding = new Padding(2, 0, 0, 0);
            iconButton6.Size = new Size(162, 71);
            iconButton6.TabIndex = 6;
            iconButton6.Text = "إدارة العملاء";
            iconButton6.TextAlign = ContentAlignment.MiddleRight;
            iconButton6.UseVisualStyleBackColor = false;
            iconButton6.Click += iconButton6_Click;
            // 
            // iconButton1
            // 
            iconButton1.BackColor = SystemColors.ButtonShadow;
            iconButton1.Dock = DockStyle.Top;
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = new Font("Changa Medium", 11.249999F, FontStyle.Bold);
            iconButton1.ForeColor = Color.White;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.PlusMinus;
            iconButton1.IconColor = Color.FromArgb(128, 255, 255);
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 45;
            iconButton1.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton1.Location = new Point(0, 71);
            iconButton1.Margin = new Padding(5, 5, 3, 3);
            iconButton1.Name = "iconButton1";
            iconButton1.Padding = new Padding(2, 0, 0, 0);
            iconButton1.Size = new Size(162, 71);
            iconButton1.TabIndex = 5;
            iconButton1.Text = "إدارة الخدمات";
            iconButton1.TextAlign = ContentAlignment.MiddleRight;
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;
            // 
            // iconButton2
            // 
            iconButton2.BackColor = SystemColors.ButtonShadow;
            iconButton2.Dock = DockStyle.Top;
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.Font = new Font("Changa Medium", 11.249999F, FontStyle.Bold);
            iconButton2.ForeColor = Color.White;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.PlusMinus;
            iconButton2.IconColor = Color.FromArgb(128, 255, 255);
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 45;
            iconButton2.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton2.Location = new Point(0, 0);
            iconButton2.Margin = new Padding(5, 5, 3, 3);
            iconButton2.Name = "iconButton2";
            iconButton2.Padding = new Padding(2, 0, 0, 0);
            iconButton2.Size = new Size(162, 71);
            iconButton2.TabIndex = 4;
            iconButton2.Text = "إدارة الفئات";
            iconButton2.TextAlign = ContentAlignment.MiddleRight;
            iconButton2.UseVisualStyleBackColor = false;
            iconButton2.Click += iconButton2_Click;
            // 
            // ManagementBtn
            // 
            ManagementBtn.BackColor = SystemColors.ControlDarkDark;
            ManagementBtn.Dock = DockStyle.Top;
            ManagementBtn.Font = new Font("Changa", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ManagementBtn.ForeColor = Color.White;
            ManagementBtn.IconChar = FontAwesome.Sharp.IconChar.EllipsisH;
            ManagementBtn.IconColor = Color.FromArgb(128, 255, 255);
            ManagementBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ManagementBtn.IconSize = 45;
            ManagementBtn.ImageAlign = ContentAlignment.MiddleRight;
            ManagementBtn.Location = new Point(0, 156);
            ManagementBtn.Name = "ManagementBtn";
            ManagementBtn.Padding = new Padding(2, 0, 0, 0);
            ManagementBtn.Size = new Size(179, 71);
            ManagementBtn.TabIndex = 2;
            ManagementBtn.Text = "إدارة";
            ManagementBtn.TextAlign = ContentAlignment.MiddleRight;
            ManagementBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
            ManagementBtn.UseVisualStyleBackColor = false;
            ManagementBtn.Click += ManagementBtn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(179, 156);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(45, 48, 54);
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(MinMax);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(Exit);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(600, 46);
            panel2.TabIndex = 4;
            // 
            // MinMax
            // 
            MinMax.BackColor = Color.FromArgb(255, 128, 0);
            MinMax.FlatAppearance.BorderSize = 0;
            MinMax.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 128);
            MinMax.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 64, 0);
            MinMax.FlatStyle = FlatStyle.Flat;
            MinMax.Font = new Font("Changa Medium", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MinMax.IconChar = FontAwesome.Sharp.IconChar.Maximize;
            MinMax.IconColor = Color.White;
            MinMax.IconFont = FontAwesome.Sharp.IconFont.Solid;
            MinMax.IconSize = 20;
            MinMax.Location = new Point(36, 7);
            MinMax.Name = "MinMax";
            MinMax.Size = new Size(20, 20);
            MinMax.TabIndex = 4;
            MinMax.UseVisualStyleBackColor = false;
            MinMax.Click += MinMax_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Changa ExtraBold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(399, 0);
            label1.Name = "label1";
            label1.Size = new Size(104, 43);
            label1.TabIndex = 3;
            label1.Text = "الرئيسية ";
            // 
            // ContentPanle
            // 
            ContentPanle.Controls.Add(progressBar1);
            ContentPanle.Controls.Add(pictureBox2);
            ContentPanle.Dock = DockStyle.Fill;
            ContentPanle.Location = new Point(0, 46);
            ContentPanle.Name = "ContentPanle";
            ContentPanle.Size = new Size(600, 404);
            ContentPanle.TabIndex = 5;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(38, 348);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(525, 23);
            progressBar1.TabIndex = 1;
            progressBar1.Click += progressBar1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Dock = DockStyle.Fill;
            pictureBox2.Image = Properties.Resources.Untitled_1;
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(600, 404);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // DashBoard
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(800, 450);
            Controls.Add(ContentPanle);
            Controls.Add(panel2);
            Controls.Add(MainList);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "DashBoard";
            Text = "DashBoard";
            Load += DashBoard_Load;
            MainList.ResumeLayout(false);
            panelForReports.ResumeLayout(false);
            panelForManage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ContentPanle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FontAwesome.Sharp.IconButton Exit;
        private Panel MainList;
        private FontAwesome.Sharp.IconButton ManagementBtn;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Panel panelForManage;
        private FontAwesome.Sharp.IconButton iconButton2;
        private Panel panelForReports;
        private FontAwesome.Sharp.IconButton ReportsBtn;
        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton iconButton4;
        private Label label1;
        private FontAwesome.Sharp.IconButton MinMax;
        private FontAwesome.Sharp.IconButton iconButton3;
        private Panel ContentPanle;
        private FontAwesome.Sharp.IconButton iconButton6;
        private FontAwesome.Sharp.IconButton iconButton7;
        private FontAwesome.Sharp.IconButton iconButton5;
        private FontAwesome.Sharp.IconButton iconButton8;
        private FontAwesome.Sharp.IconButton iconButton9;
        private FontAwesome.Sharp.IconButton iconButton10;
        private PictureBox pictureBox2;
        private ProgressBar progressBar1;
    }
}