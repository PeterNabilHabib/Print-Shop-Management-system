namespace Natee
{
    partial class CrudServices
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
            AddService = new FontAwesome.Sharp.IconButton();
            DGVServices = new DataGridView();
            label1 = new Label();
            NameOfService = new TextBox();
            label2 = new Label();
            DescText = new TextBox();
            label3 = new Label();
            label4 = new Label();
            Cats = new ComboBox();
            TrueSelect = new RadioButton();
            FalseSelect = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)DGVServices).BeginInit();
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
            SearchBtn.Location = new Point(907, 37);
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
            DeleteBtn.Location = new Point(365, 512);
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
            SearchText.Location = new Point(654, 32);
            SearchText.Name = "SearchText";
            SearchText.RightToLeft = RightToLeft.Yes;
            SearchText.Size = new Size(247, 42);
            SearchText.TabIndex = 13;
            SearchText.TextAlign = HorizontalAlignment.Center;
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
            UpdateBtn.Location = new Point(365, 441);
            UpdateBtn.Name = "UpdateBtn";
            UpdateBtn.RightToLeft = RightToLeft.Yes;
            UpdateBtn.Size = new Size(115, 45);
            UpdateBtn.TabIndex = 12;
            UpdateBtn.Text = "تعديل";
            UpdateBtn.TextAlign = ContentAlignment.MiddleRight;
            UpdateBtn.UseVisualStyleBackColor = false;
            UpdateBtn.Click += UpdateBtn_Click;
            // 
            // AddService
            // 
            AddService.BackColor = SystemColors.ControlDarkDark;
            AddService.FlatAppearance.MouseDownBackColor = Color.Green;
            AddService.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            AddService.FlatStyle = FlatStyle.Flat;
            AddService.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            AddService.ForeColor = Color.White;
            AddService.IconChar = FontAwesome.Sharp.IconChar.Add;
            AddService.IconColor = Color.White;
            AddService.IconFont = FontAwesome.Sharp.IconFont.Auto;
            AddService.IconSize = 35;
            AddService.ImageAlign = ContentAlignment.TopLeft;
            AddService.Location = new Point(365, 369);
            AddService.Name = "AddService";
            AddService.RightToLeft = RightToLeft.Yes;
            AddService.Size = new Size(115, 45);
            AddService.TabIndex = 11;
            AddService.Text = "إضافة";
            AddService.TextAlign = ContentAlignment.MiddleRight;
            AddService.UseVisualStyleBackColor = false;
            AddService.Click += AddService_Click;
            // 
            // DGVServices
            // 
            DGVServices.AllowUserToAddRows = false;
            DGVServices.AllowUserToDeleteRows = false;
            DGVServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVServices.Cursor = Cursors.Hand;
            DGVServices.Location = new Point(158, 80);
            DGVServices.Name = "DGVServices";
            DGVServices.ReadOnly = true;
            DGVServices.RightToLeft = RightToLeft.Yes;
            DGVServices.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            DGVServices.Size = new Size(849, 242);
            DGVServices.TabIndex = 10;
            DGVServices.RowHeaderMouseClick += DGVServices_RowHeaderMouseClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(810, 354);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(120, 39);
            label1.TabIndex = 9;
            label1.Text = "اسم الخدمة ";
            // 
            // NameOfService
            // 
            NameOfService.Location = new Point(630, 351);
            NameOfService.Name = "NameOfService";
            NameOfService.RightToLeft = RightToLeft.Yes;
            NameOfService.Size = new Size(147, 42);
            NameOfService.TabIndex = 8;
            NameOfService.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(810, 420);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(126, 39);
            label2.TabIndex = 17;
            label2.Text = "وصف الخدمة";
            // 
            // DescText
            // 
            DescText.Location = new Point(630, 417);
            DescText.Name = "DescText";
            DescText.RightToLeft = RightToLeft.Yes;
            DescText.Size = new Size(147, 42);
            DescText.TabIndex = 16;
            DescText.TextAlign = HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(878, 478);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(52, 39);
            label3.TabIndex = 19;
            label3.Text = "متاح";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(826, 541);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(104, 39);
            label4.TabIndex = 21;
            label4.Text = "اسم الفئة ";
            // 
            // Cats
            // 
            Cats.DropDownStyle = ComboBoxStyle.DropDownList;
            Cats.FormattingEnabled = true;
            Cats.Location = new Point(630, 538);
            Cats.Name = "Cats";
            Cats.RightToLeft = RightToLeft.Yes;
            Cats.Size = new Size(147, 47);
            Cats.TabIndex = 23;
            // 
            // TrueSelect
            // 
            TrueSelect.AutoSize = true;
            TrueSelect.ForeColor = Color.White;
            TrueSelect.Location = new Point(614, 478);
            TrueSelect.Name = "TrueSelect";
            TrueSelect.RightToLeft = RightToLeft.Yes;
            TrueSelect.Size = new Size(66, 43);
            TrueSelect.TabIndex = 24;
            TrueSelect.TabStop = true;
            TrueSelect.Text = "نعم";
            TrueSelect.UseVisualStyleBackColor = true;
            // 
            // FalseSelect
            // 
            FalseSelect.AutoSize = true;
            FalseSelect.ForeColor = Color.White;
            FalseSelect.Location = new Point(720, 478);
            FalseSelect.Name = "FalseSelect";
            FalseSelect.RightToLeft = RightToLeft.Yes;
            FalseSelect.Size = new Size(47, 43);
            FalseSelect.TabIndex = 25;
            FalseSelect.TabStop = true;
            FalseSelect.Text = "لا";
            FalseSelect.UseVisualStyleBackColor = true;
            // 
            // CrudServices
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1019, 587);
            Controls.Add(FalseSelect);
            Controls.Add(TrueSelect);
            Controls.Add(Cats);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(DescText);
            Controls.Add(SearchBtn);
            Controls.Add(DeleteBtn);
            Controls.Add(SearchText);
            Controls.Add(UpdateBtn);
            Controls.Add(AddService);
            Controls.Add(DGVServices);
            Controls.Add(label1);
            Controls.Add(NameOfService);
            Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 8, 4, 8);
            Name = "CrudServices";
            RightToLeftLayout = true;
            Text = "CrudServices";
            ((System.ComponentModel.ISupportInitialize)DGVServices).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FontAwesome.Sharp.IconButton SearchBtn;
        private FontAwesome.Sharp.IconButton DeleteBtn;
        private TextBox SearchText;
        private FontAwesome.Sharp.IconButton UpdateBtn;
        private FontAwesome.Sharp.IconButton AddService;
        private DataGridView DGVServices;
        private Label label1;
        private TextBox NameOfService;
        private Label label2;
        private TextBox DescText;
        private Label label3;
        private Label label4;
        private ComboBox Cats;
        private RadioButton TrueSelect;
        private RadioButton FalseSelect;
    }
}