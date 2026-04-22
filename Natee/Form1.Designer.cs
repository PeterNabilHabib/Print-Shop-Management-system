namespace Natee
{
    partial class Home
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            ActivePasswordText = new FontAwesome.Sharp.IconButton();
            ActiveUserText = new FontAwesome.Sharp.IconButton();
            Password = new TextBox();
            UserName = new TextBox();
            login = new FontAwesome.Sharp.IconButton();
            Exit = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(45, 48, 54);
            pictureBox1.Dock = DockStyle.Left;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(375, 587);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Font = new Font("Changa", 27.7499962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkGray;
            label1.Location = new Point(422, 31);
            label1.Name = "label1";
            label1.Size = new Size(265, 76);
            label1.TabIndex = 14;
            label1.Text = "تسجيل الدخول";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ActivePasswordText
            // 
            ActivePasswordText.BackColor = Color.DimGray;
            ActivePasswordText.Cursor = Cursors.Hand;
            ActivePasswordText.FlatAppearance.BorderColor = Color.Silver;
            ActivePasswordText.FlatAppearance.MouseDownBackColor = Color.Gray;
            ActivePasswordText.FlatAppearance.MouseOverBackColor = Color.Gray;
            ActivePasswordText.FlatStyle = FlatStyle.Flat;
            ActivePasswordText.Font = new Font("Changa", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ActivePasswordText.ForeColor = SystemColors.AppWorkspace;
            ActivePasswordText.IconChar = FontAwesome.Sharp.IconChar.Lock;
            ActivePasswordText.IconColor = Color.DarkGray;
            ActivePasswordText.IconFont = FontAwesome.Sharp.IconFont.Solid;
            ActivePasswordText.IconSize = 30;
            ActivePasswordText.Location = new Point(650, 262);
            ActivePasswordText.Name = "ActivePasswordText";
            ActivePasswordText.Size = new Size(40, 40);
            ActivePasswordText.TabIndex = 13;
            ActivePasswordText.TextAlign = ContentAlignment.MiddleLeft;
            ActivePasswordText.UseVisualStyleBackColor = false;
            ActivePasswordText.Click += ActivePasswordText_Click;
            // 
            // ActiveUserText
            // 
            ActiveUserText.BackColor = Color.DimGray;
            ActiveUserText.Cursor = Cursors.Hand;
            ActiveUserText.FlatAppearance.BorderColor = Color.Silver;
            ActiveUserText.FlatAppearance.MouseDownBackColor = Color.Gray;
            ActiveUserText.FlatAppearance.MouseOverBackColor = Color.Gray;
            ActiveUserText.FlatStyle = FlatStyle.Flat;
            ActiveUserText.Font = new Font("Changa", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ActiveUserText.ForeColor = SystemColors.AppWorkspace;
            ActiveUserText.IconChar = FontAwesome.Sharp.IconChar.User;
            ActiveUserText.IconColor = Color.DarkGray;
            ActiveUserText.IconFont = FontAwesome.Sharp.IconFont.Solid;
            ActiveUserText.IconSize = 30;
            ActiveUserText.Location = new Point(650, 169);
            ActiveUserText.Name = "ActiveUserText";
            ActiveUserText.Size = new Size(40, 40);
            ActiveUserText.TabIndex = 12;
            ActiveUserText.UseVisualStyleBackColor = false;
            ActiveUserText.Click += ActiveUserText_Click_1;
            // 
            // Password
            // 
            Password.BackColor = Color.LightGray;
            Password.BorderStyle = BorderStyle.None;
            Password.Cursor = Cursors.IBeam;
            Password.Font = new Font("Changa", 18F);
            Password.ForeColor = Color.FromArgb(64, 64, 64);
            Password.Location = new Point(420, 258);
            Password.Name = "Password";
            Password.PasswordChar = '*';
            Password.PlaceholderText = "كلمة المرور";
            Password.Size = new Size(221, 45);
            Password.TabIndex = 11;
            Password.TextAlign = HorizontalAlignment.Center;
            Password.UseSystemPasswordChar = true;
            Password.UseWaitCursor = true;
            Password.KeyDown += Password_KeyDown;
            // 
            // UserName
            // 
            UserName.BackColor = Color.LightGray;
            UserName.BorderStyle = BorderStyle.None;
            UserName.Cursor = Cursors.IBeam;
            UserName.Font = new Font("Changa", 18F);
            UserName.ForeColor = Color.FromArgb(64, 64, 64);
            UserName.Location = new Point(420, 166);
            UserName.Name = "UserName";
            UserName.PlaceholderText = "اسم المستخدم";
            UserName.Size = new Size(221, 45);
            UserName.TabIndex = 10;
            UserName.TextAlign = HorizontalAlignment.Center;
            UserName.KeyDown += UserName_KeyDown;
            // 
            // login
            // 
            login.BackColor = Color.DimGray;
            login.Cursor = Cursors.Hand;
            login.FlatAppearance.BorderColor = Color.FromArgb(192, 192, 255);
            login.FlatAppearance.MouseDownBackColor = Color.Navy;
            login.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 0, 192);
            login.FlatStyle = FlatStyle.Flat;
            login.Font = new Font("Changa", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            login.ForeColor = SystemColors.AppWorkspace;
            login.IconChar = FontAwesome.Sharp.IconChar.HomeLg;
            login.IconColor = Color.DarkGray;
            login.IconFont = FontAwesome.Sharp.IconFont.Solid;
            login.IconSize = 40;
            login.ImageAlign = ContentAlignment.MiddleRight;
            login.Location = new Point(440, 358);
            login.Name = "login";
            login.Size = new Size(214, 60);
            login.TabIndex = 9;
            login.Text = "تسجيل دخول";
            login.TextAlign = ContentAlignment.MiddleLeft;
            login.UseVisualStyleBackColor = false;
            login.Click += login_Click_1;
            // 
            // Exit
            // 
            Exit.BackColor = Color.DimGray;
            Exit.FlatAppearance.BorderSize = 0;
            Exit.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 0, 0);
            Exit.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 0, 0);
            Exit.FlatStyle = FlatStyle.Flat;
            Exit.Font = new Font("Changa", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Exit.ForeColor = SystemColors.AppWorkspace;
            Exit.IconChar = FontAwesome.Sharp.IconChar.X;
            Exit.IconColor = Color.DarkGray;
            Exit.IconFont = FontAwesome.Sharp.IconFont.Solid;
            Exit.IconSize = 40;
            Exit.ImageAlign = ContentAlignment.MiddleRight;
            Exit.Location = new Point(440, 507);
            Exit.Name = "Exit";
            Exit.Size = new Size(214, 60);
            Exit.TabIndex = 8;
            Exit.Text = "إغلاق التطبيق";
            Exit.TextAlign = ContentAlignment.MiddleLeft;
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += Exit_Click;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(45, 48, 54);
            ClientSize = new Size(723, 587);
            Controls.Add(label1);
            Controls.Add(ActivePasswordText);
            Controls.Add(ActiveUserText);
            Controls.Add(Password);
            Controls.Add(UserName);
            Controls.Add(login);
            Controls.Add(Exit);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Home";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "الرئيسية ";
            Load += Home_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private FontAwesome.Sharp.IconButton ActivePasswordText;
        private FontAwesome.Sharp.IconButton ActiveUserText;
        private TextBox Password;
        private TextBox UserName;
        private FontAwesome.Sharp.IconButton login;
        private FontAwesome.Sharp.IconButton Exit;
    }
}
