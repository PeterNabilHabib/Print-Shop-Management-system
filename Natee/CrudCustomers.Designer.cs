namespace Natee
{
    partial class CrudCustomers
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
            label2 = new Label();
            PhoneText = new TextBox();
            label1 = new Label();
            NameOfCustomer = new TextBox();
            DGVCustomers = new DataGridView();
            DeleteBtn = new FontAwesome.Sharp.IconButton();
            UpdateBtn = new FontAwesome.Sharp.IconButton();
            AddCustomer = new FontAwesome.Sharp.IconButton();
            panel1 = new Panel();
            DGVCrudPrices = new DataGridView();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            label3 = new Label();
            label6 = new Label();
            CustomerCombo = new ComboBox();
            numericUpDown1 = new NumericUpDown();
            PreviousDebtText = new TextBox();
            label5 = new Label();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            label8 = new Label();
            panel2 = new Panel();
            Catcombo = new ComboBox();
            label4 = new Label();
            panel3 = new Panel();
            label7 = new Label();
            comboBox1 = new ComboBox();
            iconButton3 = new FontAwesome.Sharp.IconButton();
            IDCust = new NumericUpDown();
            label9 = new Label();
            SearchBtn = new FontAwesome.Sharp.IconButton();
            SearchText = new TextBox();
            ((System.ComponentModel.ISupportInitialize)DGVCustomers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DGVCrudPrices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)IDCust).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(1281, 707);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(108, 39);
            label2.TabIndex = 21;
            label2.Text = "رقم الهاتف";
            // 
            // PhoneText
            // 
            PhoneText.Location = new Point(1046, 704);
            PhoneText.Name = "PhoneText";
            PhoneText.RightToLeft = RightToLeft.Yes;
            PhoneText.Size = new Size(202, 42);
            PhoneText.TabIndex = 20;
            PhoneText.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(1271, 641);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(118, 39);
            label1.TabIndex = 19;
            label1.Text = "اسم العميل ";
            // 
            // NameOfCustomer
            // 
            NameOfCustomer.Location = new Point(1046, 638);
            NameOfCustomer.Name = "NameOfCustomer";
            NameOfCustomer.RightToLeft = RightToLeft.Yes;
            NameOfCustomer.Size = new Size(202, 42);
            NameOfCustomer.TabIndex = 18;
            NameOfCustomer.TextAlign = HorizontalAlignment.Center;
            // 
            // DGVCustomers
            // 
            DGVCustomers.AllowUserToAddRows = false;
            DGVCustomers.AllowUserToDeleteRows = false;
            DGVCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVCustomers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DGVCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVCustomers.Location = new Point(916, 55);
            DGVCustomers.Name = "DGVCustomers";
            DGVCustomers.ReadOnly = true;
            DGVCustomers.RightToLeft = RightToLeft.Yes;
            DGVCustomers.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            DGVCustomers.Size = new Size(515, 528);
            DGVCustomers.TabIndex = 22;
            DGVCustomers.RowHeaderMouseClick += DGVCustomers_RowHeaderMouseClick;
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
            DeleteBtn.Location = new Point(984, 774);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.RightToLeft = RightToLeft.Yes;
            DeleteBtn.Size = new Size(115, 45);
            DeleteBtn.TabIndex = 25;
            DeleteBtn.Text = "حذف";
            DeleteBtn.TextAlign = ContentAlignment.MiddleRight;
            DeleteBtn.UseVisualStyleBackColor = false;
            DeleteBtn.Click += DeleteBtn_Click;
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
            UpdateBtn.Location = new Point(1133, 774);
            UpdateBtn.Name = "UpdateBtn";
            UpdateBtn.RightToLeft = RightToLeft.Yes;
            UpdateBtn.Size = new Size(115, 45);
            UpdateBtn.TabIndex = 24;
            UpdateBtn.Text = "تعديل";
            UpdateBtn.TextAlign = ContentAlignment.MiddleRight;
            UpdateBtn.UseVisualStyleBackColor = false;
            UpdateBtn.Click += UpdateBtn_Click;
            // 
            // AddCustomer
            // 
            AddCustomer.BackColor = SystemColors.ControlDarkDark;
            AddCustomer.FlatAppearance.MouseDownBackColor = Color.Green;
            AddCustomer.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            AddCustomer.FlatStyle = FlatStyle.Flat;
            AddCustomer.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            AddCustomer.ForeColor = Color.White;
            AddCustomer.IconChar = FontAwesome.Sharp.IconChar.Add;
            AddCustomer.IconColor = Color.White;
            AddCustomer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            AddCustomer.IconSize = 35;
            AddCustomer.ImageAlign = ContentAlignment.TopLeft;
            AddCustomer.Location = new Point(1286, 774);
            AddCustomer.Name = "AddCustomer";
            AddCustomer.RightToLeft = RightToLeft.Yes;
            AddCustomer.Size = new Size(115, 45);
            AddCustomer.TabIndex = 23;
            AddCustomer.Text = "إضافة";
            AddCustomer.TextAlign = ContentAlignment.MiddleRight;
            AddCustomer.UseVisualStyleBackColor = false;
            AddCustomer.Click += AddService_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(830, -1);
            panel1.Name = "panel1";
            panel1.RightToLeft = RightToLeft.Yes;
            panel1.Size = new Size(16, 844);
            panel1.TabIndex = 26;
            // 
            // DGVCrudPrices
            // 
            DGVCrudPrices.AllowUserToAddRows = false;
            DGVCrudPrices.AllowUserToDeleteRows = false;
            DGVCrudPrices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVCrudPrices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVCrudPrices.Location = new Point(201, 84);
            DGVCrudPrices.Name = "DGVCrudPrices";
            DGVCrudPrices.ReadOnly = true;
            DGVCrudPrices.RightToLeft = RightToLeft.Yes;
            DGVCrudPrices.Size = new Size(391, 510);
            DGVCrudPrices.TabIndex = 27;
            DGVCrudPrices.RowHeaderMouseClick += DGVCrudPrices_RowHeaderMouseClick;
            // 
            // iconButton1
            // 
            iconButton1.BackColor = SystemColors.ControlDarkDark;
            iconButton1.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 64, 0);
            iconButton1.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 0);
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            iconButton1.ForeColor = Color.White;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Repeat;
            iconButton1.IconColor = Color.White;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 35;
            iconButton1.ImageAlign = ContentAlignment.TopLeft;
            iconButton1.Location = new Point(655, 560);
            iconButton1.Name = "iconButton1";
            iconButton1.RightToLeft = RightToLeft.Yes;
            iconButton1.Size = new Size(115, 45);
            iconButton1.TabIndex = 30;
            iconButton1.Text = "تعديل";
            iconButton1.TextAlign = ContentAlignment.MiddleRight;
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(657, 350);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(120, 39);
            label3.TabIndex = 34;
            label3.Text = "سعر الخدمة ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(662, 119);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.Yes;
            label6.Size = new Size(110, 39);
            label6.TabIndex = 42;
            label6.Text = "اختر العميل ";
            // 
            // CustomerCombo
            // 
            CustomerCombo.FormattingEnabled = true;
            CustomerCombo.Location = new Point(619, 161);
            CustomerCombo.Name = "CustomerCombo";
            CustomerCombo.RightToLeft = RightToLeft.Yes;
            CustomerCombo.Size = new Size(186, 47);
            CustomerCombo.TabIndex = 41;
            CustomerCombo.SelectedIndexChanged += CustomerCombo_SelectedIndexChanged;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(619, 392);
            numericUpDown1.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.RightToLeft = RightToLeft.Yes;
            numericUpDown1.Size = new Size(186, 42);
            numericUpDown1.TabIndex = 43;
            // 
            // PreviousDebtText
            // 
            PreviousDebtText.Enabled = false;
            PreviousDebtText.Location = new Point(19, 24);
            PreviousDebtText.Name = "PreviousDebtText";
            PreviousDebtText.RightToLeft = RightToLeft.Yes;
            PreviousDebtText.Size = new Size(147, 42);
            PreviousDebtText.TabIndex = 44;
            PreviousDebtText.TextAlign = HorizontalAlignment.Center;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(172, 27);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.Yes;
            label5.Size = new Size(110, 39);
            label5.TabIndex = 45;
            label5.Text = "المستحقات";
            // 
            // iconButton2
            // 
            iconButton2.BackColor = SystemColors.ControlDarkDark;
            iconButton2.FlatAppearance.MouseDownBackColor = Color.Green;
            iconButton2.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            iconButton2.ForeColor = Color.White;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.Whatsapp;
            iconButton2.IconColor = Color.White;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 35;
            iconButton2.Location = new Point(45, 89);
            iconButton2.Name = "iconButton2";
            iconButton2.RightToLeft = RightToLeft.Yes;
            iconButton2.Size = new Size(39, 39);
            iconButton2.TabIndex = 77;
            iconButton2.TextAlign = ContentAlignment.MiddleRight;
            iconButton2.UseVisualStyleBackColor = false;
            iconButton2.Click += iconButton2_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.White;
            label8.Location = new Point(110, 89);
            label8.Name = "label8";
            label8.RightToLeft = RightToLeft.Yes;
            label8.Size = new Size(151, 39);
            label8.TabIndex = 78;
            label8.Text = "تنبيه المستحقات";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(label8);
            panel2.Controls.Add(PreviousDebtText);
            panel2.Controls.Add(iconButton2);
            panel2.Controls.Add(label5);
            panel2.Location = new Point(492, 636);
            panel2.Name = "panel2";
            panel2.Size = new Size(303, 195);
            panel2.TabIndex = 79;
            // 
            // Catcombo
            // 
            Catcombo.FormattingEnabled = true;
            Catcombo.Location = new Point(201, 31);
            Catcombo.Name = "Catcombo";
            Catcombo.RightToLeft = RightToLeft.Yes;
            Catcombo.Size = new Size(186, 47);
            Catcombo.TabIndex = 80;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(404, 34);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(94, 39);
            label4.TabIndex = 81;
            label4.Text = "حدد الفئة";
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(label7);
            panel3.Controls.Add(comboBox1);
            panel3.Controls.Add(iconButton3);
            panel3.Location = new Point(202, 636);
            panel3.Name = "panel3";
            panel3.Size = new Size(284, 195);
            panel3.TabIndex = 80;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(233, 22);
            label7.Name = "label7";
            label7.RightToLeft = RightToLeft.Yes;
            label7.Size = new Size(44, 39);
            label7.TabIndex = 79;
            label7.Text = "إلي";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(8, 19);
            comboBox1.Name = "comboBox1";
            comboBox1.RightToLeft = RightToLeft.Yes;
            comboBox1.Size = new Size(208, 47);
            comboBox1.TabIndex = 83;
            // 
            // iconButton3
            // 
            iconButton3.BackColor = SystemColors.ControlDarkDark;
            iconButton3.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 64, 0);
            iconButton3.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 0);
            iconButton3.FlatStyle = FlatStyle.Flat;
            iconButton3.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            iconButton3.ForeColor = Color.White;
            iconButton3.IconChar = FontAwesome.Sharp.IconChar.Copy;
            iconButton3.IconColor = Color.White;
            iconButton3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton3.IconSize = 35;
            iconButton3.ImageAlign = ContentAlignment.TopLeft;
            iconButton3.Location = new Point(79, 123);
            iconButton3.Name = "iconButton3";
            iconButton3.RightToLeft = RightToLeft.Yes;
            iconButton3.Size = new Size(115, 45);
            iconButton3.TabIndex = 82;
            iconButton3.Text = "نسخ";
            iconButton3.TextAlign = ContentAlignment.MiddleRight;
            iconButton3.UseVisualStyleBackColor = false;
            iconButton3.Click += iconButton3_Click;
            // 
            // IDCust
            // 
            IDCust.Location = new Point(619, 273);
            IDCust.Name = "IDCust";
            IDCust.RightToLeft = RightToLeft.Yes;
            IDCust.Size = new Size(186, 42);
            IDCust.TabIndex = 82;
            IDCust.ValueChanged += IDCust_ValueChanged;
            IDCust.KeyDown += IDCust_KeyDown;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.White;
            label9.Location = new Point(657, 219);
            label9.Name = "label9";
            label9.RightToLeft = RightToLeft.Yes;
            label9.Size = new Size(113, 39);
            label9.TabIndex = 83;
            label9.Text = "رقم العميل ";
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
            SearchBtn.Location = new Point(1319, 12);
            SearchBtn.Name = "SearchBtn";
            SearchBtn.RightToLeft = RightToLeft.Yes;
            SearchBtn.Size = new Size(100, 36);
            SearchBtn.TabIndex = 85;
            SearchBtn.Text = "بحث";
            SearchBtn.TextAlign = ContentAlignment.MiddleRight;
            SearchBtn.UseVisualStyleBackColor = false;
            SearchBtn.Click += SearchBtn_Click;
            // 
            // SearchText
            // 
            SearchText.Location = new Point(1178, 6);
            SearchText.Name = "SearchText";
            SearchText.RightToLeft = RightToLeft.Yes;
            SearchText.Size = new Size(135, 42);
            SearchText.TabIndex = 84;
            SearchText.TextAlign = HorizontalAlignment.Center;
            // 
            // CrudCustomers
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1386, 749);
            Controls.Add(SearchBtn);
            Controls.Add(SearchText);
            Controls.Add(label9);
            Controls.Add(IDCust);
            Controls.Add(panel3);
            Controls.Add(label4);
            Controls.Add(Catcombo);
            Controls.Add(panel2);
            Controls.Add(numericUpDown1);
            Controls.Add(label6);
            Controls.Add(CustomerCombo);
            Controls.Add(label3);
            Controls.Add(iconButton1);
            Controls.Add(DGVCrudPrices);
            Controls.Add(panel1);
            Controls.Add(DeleteBtn);
            Controls.Add(UpdateBtn);
            Controls.Add(AddCustomer);
            Controls.Add(DGVCustomers);
            Controls.Add(label2);
            Controls.Add(PhoneText);
            Controls.Add(label1);
            Controls.Add(NameOfCustomer);
            Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5, 8, 5, 8);
            Name = "CrudCustomers";
            Text = "CrudCustomers";
            ((System.ComponentModel.ISupportInitialize)DGVCustomers).EndInit();
            ((System.ComponentModel.ISupportInitialize)DGVCrudPrices).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)IDCust).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private TextBox PhoneText;
        private Label label1;
        private TextBox NameOfCustomer;
        private DataGridView DGVCustomers;
        private FontAwesome.Sharp.IconButton DeleteBtn;
        private FontAwesome.Sharp.IconButton UpdateBtn;
        private FontAwesome.Sharp.IconButton AddCustomer;
        private Panel panel1;
        private DataGridView DGVCrudPrices;
        private FontAwesome.Sharp.IconButton iconButton1;
        private Label label3;
        private Label label6;
        private ComboBox CustomerCombo;
        private NumericUpDown numericUpDown1;
        private TextBox PreviousDebtText;
        private Label label5;
        private FontAwesome.Sharp.IconButton iconButton2;
        private Label label8;
        private Panel panel2;
        private ComboBox Catcombo;
        private Label label4;
        private Panel panel3;
        private FontAwesome.Sharp.IconButton iconButton3;
        private Label label7;
        private ComboBox comboBox1;
        private NumericUpDown IDCust;
        private Label label9;
        private FontAwesome.Sharp.IconButton SearchBtn;
        private TextBox SearchText;
    }
}