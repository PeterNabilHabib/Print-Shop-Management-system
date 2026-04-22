namespace Natee
{
    partial class CrudCategory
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
            NameOfCat = new TextBox();
            label1 = new Label();
            DGVCat = new DataGridView();
            AddCat = new FontAwesome.Sharp.IconButton();
            UpdateBtn = new FontAwesome.Sharp.IconButton();
            SearchText = new TextBox();
            DeleteBtn = new FontAwesome.Sharp.IconButton();
            SearchBtn = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)DGVCat).BeginInit();
            SuspendLayout();
            // 
            // NameOfCat
            // 
            NameOfCat.Location = new Point(833, 114);
            NameOfCat.Name = "NameOfCat";
            NameOfCat.RightToLeft = RightToLeft.Yes;
            NameOfCat.Size = new Size(163, 42);
            NameOfCat.TabIndex = 0;
            NameOfCat.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(1029, 117);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(104, 39);
            label1.TabIndex = 1;
            label1.Text = "اسم الفئة ";
            // 
            // DGVCat
            // 
            DGVCat.AllowUserToAddRows = false;
            DGVCat.AllowUserToDeleteRows = false;
            DGVCat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVCat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVCat.Location = new Point(363, 114);
            DGVCat.Name = "DGVCat";
            DGVCat.ReadOnly = true;
            DGVCat.RightToLeft = RightToLeft.Yes;
            DGVCat.Size = new Size(386, 385);
            DGVCat.TabIndex = 2;
            DGVCat.RowHeaderMouseClick += DGVCat_RowHeaderMouseClick;
            // 
            // AddCat
            // 
            AddCat.BackColor = SystemColors.ControlDarkDark;
            AddCat.FlatAppearance.MouseDownBackColor = Color.Green;
            AddCat.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            AddCat.FlatStyle = FlatStyle.Flat;
            AddCat.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            AddCat.ForeColor = Color.White;
            AddCat.IconChar = FontAwesome.Sharp.IconChar.Add;
            AddCat.IconColor = Color.White;
            AddCat.IconFont = FontAwesome.Sharp.IconFont.Auto;
            AddCat.IconSize = 35;
            AddCat.ImageAlign = ContentAlignment.TopLeft;
            AddCat.Location = new Point(859, 185);
            AddCat.Name = "AddCat";
            AddCat.RightToLeft = RightToLeft.Yes;
            AddCat.Size = new Size(115, 45);
            AddCat.TabIndex = 3;
            AddCat.Text = "إضافة";
            AddCat.TextAlign = ContentAlignment.MiddleRight;
            AddCat.UseVisualStyleBackColor = false;
            AddCat.Click += AddCat_Click;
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
            UpdateBtn.Location = new Point(859, 252);
            UpdateBtn.Name = "UpdateBtn";
            UpdateBtn.RightToLeft = RightToLeft.Yes;
            UpdateBtn.Size = new Size(115, 45);
            UpdateBtn.TabIndex = 4;
            UpdateBtn.Text = "تعديل";
            UpdateBtn.TextAlign = ContentAlignment.MiddleRight;
            UpdateBtn.UseVisualStyleBackColor = false;
            UpdateBtn.Click += UpdateBtn_Click;
            // 
            // SearchText
            // 
            SearchText.Location = new Point(509, 66);
            SearchText.Name = "SearchText";
            SearchText.RightToLeft = RightToLeft.Yes;
            SearchText.Size = new Size(135, 42);
            SearchText.TabIndex = 5;
            SearchText.TextAlign = HorizontalAlignment.Center;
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
            DeleteBtn.Location = new Point(859, 314);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.RightToLeft = RightToLeft.Yes;
            DeleteBtn.Size = new Size(115, 45);
            DeleteBtn.TabIndex = 6;
            DeleteBtn.Text = "حذف";
            DeleteBtn.TextAlign = ContentAlignment.MiddleRight;
            DeleteBtn.UseVisualStyleBackColor = false;
            DeleteBtn.Click += DeleteBtn_Click;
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
            SearchBtn.Location = new Point(650, 72);
            SearchBtn.Name = "SearchBtn";
            SearchBtn.RightToLeft = RightToLeft.Yes;
            SearchBtn.Size = new Size(100, 36);
            SearchBtn.TabIndex = 7;
            SearchBtn.Text = "بحث";
            SearchBtn.TextAlign = ContentAlignment.MiddleRight;
            SearchBtn.UseVisualStyleBackColor = false;
            SearchBtn.Click += SearchBtn_Click;
            // 
            // CrudCategory
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1251, 665);
            Controls.Add(SearchBtn);
            Controls.Add(DeleteBtn);
            Controls.Add(SearchText);
            Controls.Add(UpdateBtn);
            Controls.Add(AddCat);
            Controls.Add(DGVCat);
            Controls.Add(label1);
            Controls.Add(NameOfCat);
            Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 8, 4, 8);
            Name = "CrudCategory";
            Text = "CrudCategory";
            Load += CrudCategory_Load;
            ((System.ComponentModel.ISupportInitialize)DGVCat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox NameOfCat;
        private Label label1;
        private DataGridView DGVCat;
        private FontAwesome.Sharp.IconButton AddCat;
        private FontAwesome.Sharp.IconButton UpdateBtn;
        private TextBox SearchText;
        private FontAwesome.Sharp.IconButton DeleteBtn;
        private FontAwesome.Sharp.IconButton SearchBtn;
    }
}