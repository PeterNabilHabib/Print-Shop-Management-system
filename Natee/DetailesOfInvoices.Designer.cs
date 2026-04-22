namespace Natee
{
    partial class DetailesOfInvoices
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DetailesOfInvoices));
            DgvInvoiceItems = new DataGridView();
            printBtn = new Button();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            label1 = new Label();
            date = new Label();
            CustName = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)DgvInvoiceItems).BeginInit();
            SuspendLayout();
            // 
            // DgvInvoiceItems
            // 
            DgvInvoiceItems.AllowUserToAddRows = false;
            DgvInvoiceItems.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.ForeColor = Color.Black;
            DgvInvoiceItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            DgvInvoiceItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvInvoiceItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Changa Medium", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            DgvInvoiceItems.DefaultCellStyle = dataGridViewCellStyle2;
            DgvInvoiceItems.Location = new Point(170, 127);
            DgvInvoiceItems.Name = "DgvInvoiceItems";
            DgvInvoiceItems.ReadOnly = true;
            DgvInvoiceItems.RightToLeft = RightToLeft.Yes;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Changa Medium", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.NullValue = "ـــــــــ";
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            DgvInvoiceItems.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            DgvInvoiceItems.Size = new Size(672, 516);
            DgvInvoiceItems.TabIndex = 50;
            // 
            // printBtn
            // 
            printBtn.BackColor = SystemColors.ControlDark;
            printBtn.FlatAppearance.BorderColor = Color.FromArgb(255, 255, 128);
            printBtn.FlatAppearance.MouseDownBackColor = Color.Yellow;
            printBtn.FlatStyle = FlatStyle.Flat;
            printBtn.Font = new Font("Changa", 14.25F, FontStyle.Bold);
            printBtn.ForeColor = Color.White;
            printBtn.Location = new Point(429, 670);
            printBtn.Name = "printBtn";
            printBtn.Size = new Size(160, 57);
            printBtn.TabIndex = 51;
            printBtn.Text = "طباعة";
            printBtn.UseVisualStyleBackColor = false;
            printBtn.Click += printBtn_Click;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(741, 18);
            label1.Name = "label1";
            label1.Size = new Size(101, 31);
            label1.TabIndex = 52;
            label1.Text = "تاريخ الفاتورة ";
            // 
            // date
            // 
            date.AutoSize = true;
            date.Location = new Point(559, 18);
            date.Name = "date";
            date.Size = new Size(0, 31);
            date.TabIndex = 53;
            // 
            // CustName
            // 
            CustName.AutoSize = true;
            CustName.Location = new Point(559, 60);
            CustName.Name = "CustName";
            CustName.Size = new Size(0, 31);
            CustName.TabIndex = 55;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(741, 60);
            label4.Name = "label4";
            label4.Size = new Size(89, 31);
            label4.TabIndex = 54;
            label4.Text = "اسم العميل";
            // 
            // DetailesOfInvoices
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1119, 749);
            Controls.Add(CustName);
            Controls.Add(label4);
            Controls.Add(date);
            Controls.Add(label1);
            Controls.Add(printBtn);
            Controls.Add(DgvInvoiceItems);
            Font = new Font("Changa", 11.249999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            Margin = new Padding(3, 6, 3, 6);
            Name = "DetailesOfInvoices";
            Text = "تفاصيل الفاتورة ";
            ((System.ComponentModel.ISupportInitialize)DgvInvoiceItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DgvInvoiceItems;
        private Button printBtn;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
        private Label label1;
        private Label date;
        private Label CustName;
        private Label label4;
    }
}