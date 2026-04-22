namespace Natee
{
    partial class PayDebt
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PayDebt));
            titleLabel = new Label();
            lblCustomer = new Label();
            CustomerCombo = new ComboBox();
            lblDebtTitle = new Label();
            DebtLabel = new Label();
            lblAmount = new Label();
            AmountBox = new NumericUpDown();
            RemainingLabel = new Label();
            PayBtn = new Button();
            printDoc = new System.Drawing.Printing.PrintDocument();
            printPreview = new PrintPreviewDialog();
            IDCust = new NumericUpDown();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)AmountBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)IDCust).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Changa", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.Location = new Point(116, 158);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(433, 35);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "تسديد دين عميل";
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCustomer
            // 
            lblCustomer.Location = new Point(116, 240);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(123, 47);
            lblCustomer.TabIndex = 1;
            lblCustomer.Text = "اسم العميل:";
            lblCustomer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CustomerCombo
            // 
            CustomerCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            CustomerCombo.Location = new Point(249, 241);
            CustomerCombo.Name = "CustomerCombo";
            CustomerCombo.Size = new Size(300, 47);
            CustomerCombo.TabIndex = 2;
            CustomerCombo.SelectedIndexChanged += CustomerCombo_SelectedIndexChanged;
            // 
            // lblDebtTitle
            // 
            lblDebtTitle.Location = new Point(116, 296);
            lblDebtTitle.Name = "lblDebtTitle";
            lblDebtTitle.Size = new Size(110, 47);
            lblDebtTitle.TabIndex = 3;
            lblDebtTitle.Text = "إجمالي الدين المستحق:";
            lblDebtTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DebtLabel
            // 
            DebtLabel.Font = new Font("Arial", 13F, FontStyle.Bold);
            DebtLabel.ForeColor = Color.Red;
            DebtLabel.Location = new Point(249, 296);
            DebtLabel.Name = "DebtLabel";
            DebtLabel.Size = new Size(300, 30);
            DebtLabel.TabIndex = 4;
            DebtLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAmount
            // 
            lblAmount.Location = new Point(116, 351);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(110, 42);
            lblAmount.TabIndex = 5;
            lblAmount.Text = "المبلغ المدفوع:";
            lblAmount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AmountBox
            // 
            AmountBox.DecimalPlaces = 2;
            AmountBox.Location = new Point(249, 351);
            AmountBox.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            AmountBox.Name = "AmountBox";
            AmountBox.Size = new Size(300, 42);
            AmountBox.TabIndex = 6;
            AmountBox.ThousandsSeparator = true;
            AmountBox.ValueChanged += AmountBox_ValueChanged;
            // 
            // RemainingLabel
            // 
            RemainingLabel.Font = new Font("Arial", 11F, FontStyle.Bold);
            RemainingLabel.ForeColor = Color.DarkOrange;
            RemainingLabel.Location = new Point(129, 418);
            RemainingLabel.Name = "RemainingLabel";
            RemainingLabel.Size = new Size(420, 28);
            RemainingLabel.TabIndex = 7;
            RemainingLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // PayBtn
            // 
            PayBtn.BackColor = Color.FromArgb(34, 139, 34);
            PayBtn.FlatStyle = FlatStyle.Flat;
            PayBtn.Font = new Font("Changa Medium", 14.25F, FontStyle.Bold);
            PayBtn.ForeColor = Color.White;
            PayBtn.Location = new Point(269, 449);
            PayBtn.Name = "PayBtn";
            PayBtn.Size = new Size(217, 65);
            PayBtn.TabIndex = 8;
            PayBtn.Text = "تسديد وارسال واتساب";
            PayBtn.UseVisualStyleBackColor = false;
            PayBtn.Click += PayBtn_Click;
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
            printPreview.Enabled = true;
            printPreview.Icon = (Icon)resources.GetObject("printPreview.Icon");
            printPreview.Name = "printPreview";
            printPreview.Visible = false;
            // 
            // IDCust
            // 
            IDCust.Location = new Point(695, 246);
            IDCust.Name = "IDCust";
            IDCust.Size = new Size(120, 42);
            IDCust.TabIndex = 10;
            // 
            // label1
            // 
            label1.Location = new Point(555, 240);
            label1.Name = "label1";
            label1.Size = new Size(134, 47);
            label1.TabIndex = 11;
            label1.Text = "كود العميل";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PayDebt
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1394, 650);
            Controls.Add(label1);
            Controls.Add(IDCust);
            Controls.Add(titleLabel);
            Controls.Add(lblCustomer);
            Controls.Add(CustomerCombo);
            Controls.Add(lblDebtTitle);
            Controls.Add(DebtLabel);
            Controls.Add(lblAmount);
            Controls.Add(AmountBox);
            Controls.Add(RemainingLabel);
            Controls.Add(PayBtn);
            Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "PayDebt";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسديد دين عميل";
            ((System.ComponentModel.ISupportInitialize)AmountBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)IDCust).EndInit();
            ResumeLayout(false);
        }

        #endregion

        // Controls
        private Label titleLabel;
        private Label lblCustomer;
        private ComboBox CustomerCombo;
        private Label lblDebtTitle;
        private Label DebtLabel;
        private Label lblAmount;
        private NumericUpDown AmountBox;
        private Label RemainingLabel;
        private Button PayBtn;
        private System.Drawing.Printing.PrintDocument printDoc;
        private PrintPreviewDialog printPreview;
        private NumericUpDown IDCust;
        private Label label1;
    }
}
