namespace Natee
{
    partial class CrudUsers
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
            SearchBtn = new FontAwesome.Sharp.IconButton();
            DeleteBtn = new FontAwesome.Sharp.IconButton();
            SearchText = new TextBox();
            UpdateBtn = new FontAwesome.Sharp.IconButton();
            AddUser = new FontAwesome.Sharp.IconButton();
            DGVUsers = new DataGridView();
            label1 = new Label();
            NameOfUser = new TextBox();
            label2 = new Label();
            UserNameText = new TextBox();
            label3 = new Label();
            PasswordText = new TextBox();
            label4 = new Label();
            PhoneText = new TextBox();
            RoleEmp = new RadioButton();
            RoleAdmin = new RadioButton();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)DGVUsers).BeginInit();
            SuspendLayout();
            // 
            // SearchBtn
            // 
            SearchBtn.BackColor = SystemColors.ControlDarkDark;
            SearchBtn.FlatStyle = FlatStyle.Flat;
            SearchBtn.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            SearchBtn.ForeColor = Color.White;
            SearchBtn.IconChar = FontAwesome.Sharp.IconChar.Search;
            SearchBtn.IconColor = Color.White;
            SearchBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SearchBtn.IconSize = 35;
            SearchBtn.ImageAlign = ContentAlignment.MiddleLeft;
            SearchBtn.Location = new Point(950, 71);
            SearchBtn.Name = "SearchBtn";
            SearchBtn.RightToLeft = RightToLeft.Yes;
            SearchBtn.Size = new Size(100, 36);
            SearchBtn.TabIndex = 15;
            SearchBtn.Text = "بحث";
            SearchBtn.TextAlign = ContentAlignment.MiddleRight;
            SearchBtn.UseVisualStyleBackColor = false;
            SearchBtn.Click += SearchBtn_Click;
            // 
            // DeleteBtn
            // 
            DeleteBtn.BackColor = SystemColors.ControlDarkDark;
            DeleteBtn.FlatAppearance.MouseDownBackColor = Color.Maroon;
            DeleteBtn.FlatAppearance.MouseOverBackColor = Color.Red;
            DeleteBtn.FlatStyle = FlatStyle.Flat;
            DeleteBtn.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            DeleteBtn.ForeColor = Color.White;
            DeleteBtn.IconChar = FontAwesome.Sharp.IconChar.Trash;
            DeleteBtn.IconColor = Color.White;
            DeleteBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            DeleteBtn.IconSize = 35;
            DeleteBtn.ImageAlign = ContentAlignment.TopLeft;
            DeleteBtn.Location = new Point(396, 568);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.RightToLeft = RightToLeft.Yes;
            DeleteBtn.Size = new Size(115, 45);
            DeleteBtn.TabIndex = 14;
            DeleteBtn.Text = "حذف";
            DeleteBtn.TextAlign = ContentAlignment.MiddleRight;
            DeleteBtn.UseVisualStyleBackColor = false;
            DeleteBtn.Click += DeleteBtn_Click;
            // 
            // SearchText
            // 
            SearchText.Location = new Point(809, 65);
            SearchText.Name = "SearchText";
            SearchText.RightToLeft = RightToLeft.Yes;
            SearchText.Size = new Size(135, 42);
            SearchText.TabIndex = 13;
            SearchText.TextAlign = HorizontalAlignment.Center;
            SearchText.TextChanged += SearchText_TextChanged;
            // 
            // UpdateBtn
            // 
            UpdateBtn.BackColor = SystemColors.ControlDarkDark;
            UpdateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 64, 0);
            UpdateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 0);
            UpdateBtn.FlatStyle = FlatStyle.Flat;
            UpdateBtn.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            UpdateBtn.ForeColor = Color.White;
            UpdateBtn.IconChar = FontAwesome.Sharp.IconChar.Repeat;
            UpdateBtn.IconColor = Color.White;
            UpdateBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            UpdateBtn.IconSize = 35;
            UpdateBtn.ImageAlign = ContentAlignment.TopLeft;
            UpdateBtn.Location = new Point(396, 506);
            UpdateBtn.Name = "UpdateBtn";
            UpdateBtn.RightToLeft = RightToLeft.Yes;
            UpdateBtn.Size = new Size(115, 45);
            UpdateBtn.TabIndex = 12;
            UpdateBtn.Text = "تعديل";
            UpdateBtn.TextAlign = ContentAlignment.MiddleRight;
            UpdateBtn.UseVisualStyleBackColor = false;
            UpdateBtn.Click += UpdateBtn_Click;
            // 
            // AddUser
            // 
            AddUser.BackColor = SystemColors.ControlDarkDark;
            AddUser.FlatAppearance.MouseDownBackColor = Color.Green;
            AddUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            AddUser.FlatStyle = FlatStyle.Flat;
            AddUser.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            AddUser.ForeColor = Color.White;
            AddUser.IconChar = FontAwesome.Sharp.IconChar.Add;
            AddUser.IconColor = Color.White;
            AddUser.IconFont = FontAwesome.Sharp.IconFont.Auto;
            AddUser.IconSize = 35;
            AddUser.ImageAlign = ContentAlignment.TopLeft;
            AddUser.Location = new Point(396, 439);
            AddUser.Name = "AddUser";
            AddUser.RightToLeft = RightToLeft.Yes;
            AddUser.Size = new Size(115, 45);
            AddUser.TabIndex = 11;
            AddUser.Text = "إضافة";
            AddUser.TextAlign = ContentAlignment.MiddleRight;
            AddUser.UseVisualStyleBackColor = false;
            AddUser.Click += AddUser_Click;
            // 
            // DGVUsers
            // 
            DGVUsers.AllowUserToAddRows = false;
            DGVUsers.AllowUserToDeleteRows = false;
            DGVUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVUsers.Location = new Point(201, 113);
            DGVUsers.Name = "DGVUsers";
            DGVUsers.ReadOnly = true;
            DGVUsers.RightToLeft = RightToLeft.Yes;
            DGVUsers.Size = new Size(849, 279);
            DGVUsers.TabIndex = 10;
            DGVUsers.RowHeaderMouseClick += DGVUsers_RowHeaderMouseClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(985, 411);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(65, 39);
            label1.TabIndex = 9;
            label1.Text = "الاسم";
            // 
            // NameOfUser
            // 
            NameOfUser.Location = new Point(618, 413);
            NameOfUser.Name = "NameOfUser";
            NameOfUser.RightToLeft = RightToLeft.Yes;
            NameOfUser.Size = new Size(163, 42);
            NameOfUser.TabIndex = 8;
            NameOfUser.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(783, 534);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(267, 39);
            label2.TabIndex = 17;
            label2.Text = "اسم المستخدم (عملية الدخول)";
            // 
            // UserNameText
            // 
            UserNameText.Location = new Point(618, 536);
            UserNameText.Name = "UserNameText";
            UserNameText.RightToLeft = RightToLeft.Yes;
            UserNameText.Size = new Size(163, 42);
            UserNameText.TabIndex = 16;
            UserNameText.TextAlign = HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(936, 598);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(114, 39);
            label3.TabIndex = 19;
            label3.Text = "كلمة المرور";
            // 
            // PasswordText
            // 
            PasswordText.Location = new Point(618, 600);
            PasswordText.Name = "PasswordText";
            PasswordText.RightToLeft = RightToLeft.Yes;
            PasswordText.Size = new Size(163, 42);
            PasswordText.TabIndex = 18;
            PasswordText.TextAlign = HorizontalAlignment.Center;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(941, 466);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(108, 39);
            label4.TabIndex = 21;
            label4.Text = "رقم الهاتف";
            // 
            // PhoneText
            // 
            PhoneText.Location = new Point(618, 472);
            PhoneText.Name = "PhoneText";
            PhoneText.RightToLeft = RightToLeft.Yes;
            PhoneText.Size = new Size(163, 42);
            PhoneText.TabIndex = 20;
            PhoneText.TextAlign = HorizontalAlignment.Center;
            // 
            // RoleEmp
            // 
            RoleEmp.AutoSize = true;
            RoleEmp.ForeColor = Color.White;
            RoleEmp.Location = new Point(702, 648);
            RoleEmp.Name = "RoleEmp";
            RoleEmp.Size = new Size(95, 43);
            RoleEmp.TabIndex = 22;
            RoleEmp.TabStop = true;
            RoleEmp.Text = "موظف";
            RoleEmp.UseVisualStyleBackColor = true;
            // 
            // RoleAdmin
            // 
            RoleAdmin.AutoSize = true;
            RoleAdmin.ForeColor = Color.White;
            RoleAdmin.Location = new Point(600, 648);
            RoleAdmin.Name = "RoleAdmin";
            RoleAdmin.Size = new Size(70, 43);
            RoleAdmin.TabIndex = 23;
            RoleAdmin.TabStop = true;
            RoleAdmin.Text = "مدير";
            RoleAdmin.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(829, 648);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.Yes;
            label5.Size = new Size(221, 39);
            label5.TabIndex = 24;
            label5.Text = "دور المستخدم في النظام";
            // 
            // CrudUsers
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1143, 749);
            Controls.Add(label5);
            Controls.Add(RoleAdmin);
            Controls.Add(RoleEmp);
            Controls.Add(label4);
            Controls.Add(PhoneText);
            Controls.Add(label3);
            Controls.Add(PasswordText);
            Controls.Add(label2);
            Controls.Add(UserNameText);
            Controls.Add(SearchBtn);
            Controls.Add(DeleteBtn);
            Controls.Add(SearchText);
            Controls.Add(UpdateBtn);
            Controls.Add(AddUser);
            Controls.Add(DGVUsers);
            Controls.Add(label1);
            Controls.Add(NameOfUser);
            Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5, 8, 5, 8);
            Name = "CrudUsers";
            Text = "CrudUsers";
            ((System.ComponentModel.ISupportInitialize)DGVUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FontAwesome.Sharp.IconButton SearchBtn;
        private FontAwesome.Sharp.IconButton DeleteBtn;
        private TextBox SearchText;
        private FontAwesome.Sharp.IconButton UpdateBtn;
        private FontAwesome.Sharp.IconButton AddUser;
        private DataGridView DGVUsers;
        private Label label1;
        private TextBox NameOfUser;
        private Label label2;
        private TextBox UserNameText;
        private Label label3;
        private TextBox PasswordText;
        private Label label4;
        private TextBox PhoneText;
        private RadioButton RoleEmp;
        private RadioButton RoleAdmin;
        private Label label5;
    }
}