namespace Natee
{
    partial class MakeInvoice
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MakeInvoice));
            DGVItems = new DataGridView();
            Catcombo = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            CustomerCombo = new ComboBox();
            DGVCrudPrices = new DataGridView();
            CompleteAndPrint = new FontAwesome.Sharp.IconButton();
            DeleteBtn = new FontAwesome.Sharp.IconButton();
            TotalAmount = new TextBox();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            previous = new TextBox();
            printDoc = new System.Drawing.Printing.PrintDocument();
            printPreview = new PrintPreviewDialog();
            label5 = new Label();
            comboBox1 = new ComboBox();
            numericUpDown1 = new NumericUpDown();
            label8 = new Label();
            label9 = new Label();
            ServicePrice = new TextBox();
            label10 = new Label();
            NameService = new TextBox();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            label11 = new Label();
            PreviousDebtText = new TextBox();
            numericUpDown2 = new NumericUpDown();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)DGVItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DGVCrudPrices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            SuspendLayout();
            // 
            // DGVItems
            // 
            DGVItems.AllowUserToAddRows = false;
            DGVItems.AllowUserToDeleteRows = false;
            DGVItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVItems.Location = new Point(725, 101);
            DGVItems.Name = "DGVItems";
            DGVItems.ReadOnly = true;
            DGVItems.RightToLeft = RightToLeft.Yes;
            DGVItems.Size = new Size(622, 323);
            DGVItems.TabIndex = 1;
            // 
            // Catcombo
            // 
            Catcombo.FormattingEnabled = true;
            Catcombo.Location = new Point(244, 26);
            Catcombo.Name = "Catcombo";
            Catcombo.RightToLeft = RightToLeft.Yes;
            Catcombo.Size = new Size(186, 47);
            Catcombo.TabIndex = 52;
            Catcombo.SelectedIndexChanged += Catcombo_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(436, 34);
            label7.Name = "label7";
            label7.RightToLeft = RightToLeft.Yes;
            label7.Size = new Size(119, 39);
            label7.TabIndex = 51;
            label7.Text = "فئة الخدمات";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(1146, 37);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.Yes;
            label6.Size = new Size(110, 39);
            label6.TabIndex = 50;
            label6.Text = "اختر العميل ";
            // 
            // CustomerCombo
            // 
            CustomerCombo.FormattingEnabled = true;
            CustomerCombo.Location = new Point(958, 34);
            CustomerCombo.Name = "CustomerCombo";
            CustomerCombo.RightToLeft = RightToLeft.Yes;
            CustomerCombo.Size = new Size(186, 47);
            CustomerCombo.TabIndex = 49;
            CustomerCombo.SelectedIndexChanged += CustomerCombo_SelectedIndexChanged;
            // 
            // DGVCrudPrices
            // 
            DGVCrudPrices.AllowUserToAddRows = false;
            DGVCrudPrices.AllowUserToDeleteRows = false;
            DGVCrudPrices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVCrudPrices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVCrudPrices.Location = new Point(150, 101);
            DGVCrudPrices.Name = "DGVCrudPrices";
            DGVCrudPrices.ReadOnly = true;
            DGVCrudPrices.RightToLeft = RightToLeft.Yes;
            DGVCrudPrices.Size = new Size(472, 404);
            DGVCrudPrices.TabIndex = 48;
            DGVCrudPrices.RowHeaderMouseClick += DGVCrudPrices_RowHeaderMouseClick;
            // 
            // CompleteAndPrint
            // 
            CompleteAndPrint.BackColor = SystemColors.ControlDarkDark;
            CompleteAndPrint.FlatAppearance.MouseDownBackColor = Color.Green;
            CompleteAndPrint.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            CompleteAndPrint.FlatStyle = FlatStyle.Flat;
            CompleteAndPrint.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            CompleteAndPrint.ForeColor = Color.White;
            CompleteAndPrint.IconChar = FontAwesome.Sharp.IconChar.Whatsapp;
            CompleteAndPrint.IconColor = Color.White;
            CompleteAndPrint.IconFont = FontAwesome.Sharp.IconFont.Auto;
            CompleteAndPrint.IconSize = 45;
            CompleteAndPrint.ImageAlign = ContentAlignment.MiddleLeft;
            CompleteAndPrint.Location = new Point(716, 451);
            CompleteAndPrint.Name = "CompleteAndPrint";
            CompleteAndPrint.RightToLeft = RightToLeft.Yes;
            CompleteAndPrint.Size = new Size(228, 80);
            CompleteAndPrint.TabIndex = 53;
            CompleteAndPrint.Text = "اتمام وارسال واتساب";
            CompleteAndPrint.TextAlign = ContentAlignment.MiddleRight;
            CompleteAndPrint.UseVisualStyleBackColor = false;
            CompleteAndPrint.Click += CompleteAndPrint_Click;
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
            DeleteBtn.Location = new Point(753, 558);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.RightToLeft = RightToLeft.Yes;
            DeleteBtn.Size = new Size(163, 60);
            DeleteBtn.TabIndex = 55;
            DeleteBtn.Text = "حذف";
            DeleteBtn.TextAlign = ContentAlignment.MiddleRight;
            DeleteBtn.UseVisualStyleBackColor = false;
            DeleteBtn.Click += DeleteBtn_Click;
            // 
            // TotalAmount
            // 
            TotalAmount.Location = new Point(997, 540);
            TotalAmount.Name = "TotalAmount";
            TotalAmount.RightToLeft = RightToLeft.Yes;
            TotalAmount.Size = new Size(147, 42);
            TotalAmount.TabIndex = 56;
            TotalAmount.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(1150, 543);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(138, 39);
            label1.TabIndex = 57;
            label1.Text = "المبلغ الاجمالي";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(1150, 591);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(139, 39);
            label2.TabIndex = 59;
            label2.Text = "المبلغ المدفوع";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(997, 588);
            textBox1.Name = "textBox1";
            textBox1.RightToLeft = RightToLeft.Yes;
            textBox1.Size = new Size(147, 42);
            textBox1.TabIndex = 58;
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(1150, 639);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(134, 39);
            label3.TabIndex = 61;
            label3.Text = "المبلغ المتبقي";
            // 
            // previous
            // 
            previous.Location = new Point(997, 636);
            previous.Name = "previous";
            previous.RightToLeft = RightToLeft.Yes;
            previous.Size = new Size(147, 42);
            previous.TabIndex = 60;
            previous.TextAlign = HorizontalAlignment.Center;
            // 
            // printDoc
            // 
            printDoc.PrintPage += printDoc_PrintPage;
            // 
            // printPreview
            // 
            printPreview.AutoScrollMargin = new Size(0, 0);
            printPreview.AutoScrollMinSize = new Size(0, 0);
            printPreview.ClientSize = new Size(400, 300);
            printPreview.Document = printDoc;
            printPreview.Enabled = true;
            printPreview.Icon = (Icon)resources.GetObject("printPreview.Icon");
            printPreview.Name = "printPreviewDialog1";
            printPreview.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(1183, 453);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.Yes;
            label5.Size = new Size(101, 39);
            label5.TabIndex = 65;
            label5.Text = "حالة الدفع";
            // 
            // comboBox1
            // 
            comboBox1.Enabled = false;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(997, 445);
            comboBox1.Name = "comboBox1";
            comboBox1.RightToLeft = RightToLeft.Yes;
            comboBox1.Size = new Size(147, 47);
            comboBox1.TabIndex = 66;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(294, 551);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(154, 42);
            numericUpDown1.TabIndex = 67;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.White;
            label8.Location = new Point(501, 554);
            label8.Name = "label8";
            label8.RightToLeft = RightToLeft.Yes;
            label8.Size = new Size(72, 39);
            label8.TabIndex = 68;
            label8.Text = "الكمية";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.White;
            label9.Location = new Point(509, 651);
            label9.Name = "label9";
            label9.RightToLeft = RightToLeft.Yes;
            label9.Size = new Size(64, 39);
            label9.TabIndex = 72;
            label9.Text = "السعر";
            // 
            // ServicePrice
            // 
            ServicePrice.Enabled = false;
            ServicePrice.Location = new Point(294, 651);
            ServicePrice.Name = "ServicePrice";
            ServicePrice.RightToLeft = RightToLeft.Yes;
            ServicePrice.Size = new Size(154, 42);
            ServicePrice.TabIndex = 71;
            ServicePrice.TextAlign = HorizontalAlignment.Center;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = Color.White;
            label10.Location = new Point(458, 606);
            label10.Name = "label10";
            label10.RightToLeft = RightToLeft.Yes;
            label10.Size = new Size(115, 39);
            label10.TabIndex = 70;
            label10.Text = "اسم الخدمة";
            // 
            // NameService
            // 
            NameService.Enabled = false;
            NameService.Location = new Point(294, 603);
            NameService.Name = "NameService";
            NameService.RightToLeft = RightToLeft.Yes;
            NameService.Size = new Size(154, 42);
            NameService.TabIndex = 69;
            NameService.TextAlign = HorizontalAlignment.Center;
            // 
            // iconButton1
            // 
            iconButton1.BackColor = SystemColors.ControlDarkDark;
            iconButton1.FlatAppearance.MouseDownBackColor = Color.Green;
            iconButton1.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 192, 0);
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = new Font("Changa SemiBold", 11.999999F, FontStyle.Bold);
            iconButton1.ForeColor = Color.White;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Add;
            iconButton1.IconColor = Color.White;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 35;
            iconButton1.ImageAlign = ContentAlignment.TopLeft;
            iconButton1.Location = new Point(276, 699);
            iconButton1.Name = "iconButton1";
            iconButton1.RightToLeft = RightToLeft.Yes;
            iconButton1.Size = new Size(193, 45);
            iconButton1.TabIndex = 73;
            iconButton1.Text = "اضافة الي الفاتورة";
            iconButton1.TextAlign = ContentAlignment.MiddleRight;
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = Color.White;
            label11.Location = new Point(1174, 492);
            label11.Name = "label11";
            label11.RightToLeft = RightToLeft.Yes;
            label11.Size = new Size(110, 39);
            label11.TabIndex = 74;
            label11.Text = "المستحقات";
            // 
            // PreviousDebtText
            // 
            PreviousDebtText.Enabled = false;
            PreviousDebtText.Font = new Font("Changa", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PreviousDebtText.Location = new Point(997, 498);
            PreviousDebtText.Name = "PreviousDebtText";
            PreviousDebtText.RightToLeft = RightToLeft.Yes;
            PreviousDebtText.Size = new Size(147, 37);
            PreviousDebtText.TabIndex = 75;
            PreviousDebtText.TextAlign = HorizontalAlignment.Center;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(725, 35);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(133, 42);
            numericUpDown2.TabIndex = 76;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(881, 37);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(63, 39);
            label4.TabIndex = 77;
            label4.Text = "الكود";
            // 
            // MakeInvoice
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1370, 749);
            Controls.Add(label4);
            Controls.Add(numericUpDown2);
            Controls.Add(PreviousDebtText);
            Controls.Add(label11);
            Controls.Add(iconButton1);
            Controls.Add(label9);
            Controls.Add(ServicePrice);
            Controls.Add(label10);
            Controls.Add(NameService);
            Controls.Add(label8);
            Controls.Add(numericUpDown1);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(previous);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(TotalAmount);
            Controls.Add(DeleteBtn);
            Controls.Add(CompleteAndPrint);
            Controls.Add(Catcombo);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(CustomerCombo);
            Controls.Add(DGVCrudPrices);
            Controls.Add(DGVItems);
            Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 8, 4, 8);
            Name = "MakeInvoice";
            RightToLeftLayout = true;
            Text = "MakeInvoice";
            ((System.ComponentModel.ISupportInitialize)DGVItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)DGVCrudPrices).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView DGVItems;
        private ComboBox Catcombo;
        private Label label7;
        private Label label6;
        private ComboBox CustomerCombo;
        private DataGridView DGVCrudPrices;
        private FontAwesome.Sharp.IconButton CompleteAndPrint;
        private FontAwesome.Sharp.IconButton DeleteBtn;
        private TextBox TotalAmount;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private Label label3;
        private TextBox previous;
        private System.Drawing.Printing.PrintDocument printDoc;
        private PrintPreviewDialog printPreview;
        private Label label5;
        private ComboBox comboBox1;
        private NumericUpDown numericUpDown1;
        private Label label8;
        private Label label9;
        private TextBox ServicePrice;
        private Label label10;
        private TextBox NameService;
        private FontAwesome.Sharp.IconButton iconButton1;
        private Label label11;
        private TextBox PreviousDebtText;
        private NumericUpDown numericUpDown2;
        private Label label4;
    }
}