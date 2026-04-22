namespace Natee
{
    partial class PaymentsHistoryForm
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
            DgvPayments = new DataGridView();
            CustomerCombo = new ComboBox();
            label1 = new Label();
            btnLoad = new Button();
            label4 = new Label();
            label2 = new Label();
            ToDate = new DateTimePicker();
            FromDate = new DateTimePicker();
            label9 = new Label();
            IDCust = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)DgvPayments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)IDCust).BeginInit();
            SuspendLayout();
            // 
            // DgvPayments
            // 
            DgvPayments.AllowUserToAddRows = false;
            DgvPayments.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.ForeColor = Color.Black;
            DgvPayments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            DgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            DgvPayments.DefaultCellStyle = dataGridViewCellStyle2;
            DgvPayments.Location = new Point(385, 260);
            DgvPayments.Margin = new Padding(4, 8, 4, 8);
            DgvPayments.Name = "DgvPayments";
            DgvPayments.ReadOnly = true;
            DgvPayments.RightToLeft = RightToLeft.Yes;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.NullValue = "ـــــــــ";
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            DgvPayments.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            DgvPayments.Size = new Size(1281, 419);
            DgvPayments.TabIndex = 50;
            // 
            // CustomerCombo
            // 
            CustomerCombo.FormattingEnabled = true;
            CustomerCombo.Location = new Point(1328, 177);
            CustomerCombo.Name = "CustomerCombo";
            CustomerCombo.Size = new Size(224, 47);
            CustomerCombo.TabIndex = 51;
            CustomerCombo.SelectedIndexChanged += CustomerCombo_SelectedIndexChanged_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(1558, 185);
            label1.Name = "label1";
            label1.Size = new Size(108, 39);
            label1.TabIndex = 63;
            label1.Text = "حدد العميل";
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.ControlDark;
            btnLoad.FlatAppearance.BorderColor = Color.FromArgb(192, 192, 255);
            btnLoad.FlatAppearance.MouseDownBackColor = Color.Blue;
            btnLoad.FlatAppearance.MouseOverBackColor = Color.FromArgb(128, 128, 255);
            btnLoad.Font = new Font("Changa", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(720, 147);
            btnLoad.Name = "btnLoad";
            btnLoad.RightToLeft = RightToLeft.Yes;
            btnLoad.Size = new Size(124, 58);
            btnLoad.TabIndex = 68;
            btnLoad.Text = "تحميل";
            btnLoad.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(1237, 185);
            label4.Name = "label4";
            label4.Size = new Size(44, 39);
            label4.TabIndex = 67;
            label4.Text = "إلى";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(1238, 137);
            label2.Name = "label2";
            label2.Size = new Size(43, 39);
            label2.TabIndex = 66;
            label2.Text = "من";
            // 
            // ToDate
            // 
            ToDate.DropDownAlign = LeftRightAlignment.Right;
            ToDate.Location = new Point(901, 182);
            ToDate.MinDate = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            ToDate.Name = "ToDate";
            ToDate.Size = new Size(324, 42);
            ToDate.TabIndex = 65;
            // 
            // FromDate
            // 
            FromDate.DropDownAlign = LeftRightAlignment.Right;
            FromDate.Location = new Point(901, 134);
            FromDate.MinDate = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            FromDate.Name = "FromDate";
            FromDate.Size = new Size(324, 42);
            FromDate.TabIndex = 64;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.White;
            label9.Location = new Point(1553, 134);
            label9.Name = "label9";
            label9.RightToLeft = RightToLeft.Yes;
            label9.Size = new Size(113, 39);
            label9.TabIndex = 85;
            label9.Text = "رقم العميل ";
            // 
            // IDCust
            // 
            IDCust.Location = new Point(1328, 134);
            IDCust.Name = "IDCust";
            IDCust.RightToLeft = RightToLeft.Yes;
            IDCust.Size = new Size(118, 42);
            IDCust.TabIndex = 84;
            // 
            // PaymentsHistoryForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1778, 749);
            Controls.Add(label9);
            Controls.Add(IDCust);
            Controls.Add(btnLoad);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(ToDate);
            Controls.Add(FromDate);
            Controls.Add(label1);
            Controls.Add(CustomerCombo);
            Controls.Add(DgvPayments);
            Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 8, 4, 8);
            Name = "PaymentsHistoryForm";
            RightToLeft = RightToLeft.Yes;
            Text = "PaymentsHistoryForm";
            Load += PaymentsHistoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)DgvPayments).EndInit();
            ((System.ComponentModel.ISupportInitialize)IDCust).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DgvPayments;
        private ComboBox CustomerCombo;
        private Label label1;
        private Button btnLoad;
        private Label label4;
        private Label label2;
        private DateTimePicker ToDate;
        private DateTimePicker FromDate;
        private Label label9;
        private NumericUpDown IDCust;
    }
}