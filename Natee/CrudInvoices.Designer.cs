namespace Natee
{
    partial class CrudInvoices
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
            DgvInvoices = new DataGridView();
            button1 = new Button();
            FromDate = new DateTimePicker();
            ToDate = new DateTimePicker();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            CustomerFilter = new ComboBox();
            button2 = new Button();
            label6 = new Label();
            StatusFilter = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)DgvInvoices).BeginInit();
            SuspendLayout();
            // 
            // DgvInvoices
            // 
            DgvInvoices.AllowUserToAddRows = false;
            DgvInvoices.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.ForeColor = Color.Black;
            DgvInvoices.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            DgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvInvoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Changa Medium", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            DgvInvoices.DefaultCellStyle = dataGridViewCellStyle2;
            DgvInvoices.Location = new Point(233, 119);
            DgvInvoices.Name = "DgvInvoices";
            DgvInvoices.ReadOnly = true;
            DgvInvoices.RightToLeft = RightToLeft.Yes;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Changa Medium", 11.249999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.NullValue = "ـــــــــ";
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            DgvInvoices.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            DgvInvoices.Size = new Size(1224, 378);
            DgvInvoices.TabIndex = 49;
            DgvInvoices.RowHeaderMouseClick += DgvInvoices_RowHeaderMouseClick;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ControlDark;
            button1.FlatAppearance.BorderColor = Color.FromArgb(255, 255, 128);
            button1.FlatAppearance.MouseDownBackColor = Color.Yellow;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Changa", 14.25F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(829, 533);
            button1.Name = "button1";
            button1.Size = new Size(160, 57);
            button1.TabIndex = 50;
            button1.Text = "عرض التفاصيل";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // FromDate
            // 
            FromDate.DropDownAlign = LeftRightAlignment.Right;
            FromDate.Location = new Point(550, 22);
            FromDate.MinDate = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            FromDate.Name = "FromDate";
            FromDate.Size = new Size(281, 37);
            FromDate.TabIndex = 51;
            // 
            // ToDate
            // 
            ToDate.DropDownAlign = LeftRightAlignment.Right;
            ToDate.Location = new Point(550, 64);
            ToDate.Name = "ToDate";
            ToDate.Size = new Size(281, 37);
            ToDate.TabIndex = 52;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(841, 26);
            label2.Name = "label2";
            label2.Size = new Size(37, 33);
            label2.TabIndex = 53;
            label2.Text = "من";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(841, 71);
            label4.Name = "label4";
            label4.Size = new Size(39, 33);
            label4.TabIndex = 54;
            label4.Text = "إلي";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Changa", 11.999999F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(1151, 24);
            label5.Name = "label5";
            label5.Size = new Size(132, 33);
            label5.TabIndex = 50;
            label5.Text = "فلتر حسب العملاء";
            // 
            // CustomerFilter
            // 
            CustomerFilter.Font = new Font("Changa", 11.999999F);
            CustomerFilter.FormattingEnabled = true;
            CustomerFilter.Location = new Point(924, 21);
            CustomerFilter.Name = "CustomerFilter";
            CustomerFilter.Size = new Size(214, 41);
            CustomerFilter.TabIndex = 51;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ControlDark;
            button2.FlatAppearance.BorderColor = Color.FromArgb(192, 192, 255);
            button2.FlatAppearance.MouseDownBackColor = Color.Blue;
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(128, 128, 255);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Changa", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(1336, 48);
            button2.Name = "button2";
            button2.Size = new Size(121, 41);
            button2.TabIndex = 55;
            button2.Text = "بحث";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Changa", 11.999999F);
            label6.ForeColor = Color.White;
            label6.Location = new Point(1151, 71);
            label6.Name = "label6";
            label6.Size = new Size(113, 33);
            label6.TabIndex = 56;
            label6.Text = "فلتر حالة الدفع";
            // 
            // StatusFilter
            // 
            StatusFilter.Font = new Font("Changa", 11.999999F);
            StatusFilter.FormattingEnabled = true;
            StatusFilter.Location = new Point(924, 68);
            StatusFilter.Name = "StatusFilter";
            StatusFilter.Size = new Size(214, 41);
            StatusFilter.TabIndex = 57;
            // 
            // CrudInvoices
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1370, 749);
            Controls.Add(label6);
            Controls.Add(StatusFilter);
            Controls.Add(button2);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(CustomerFilter);
            Controls.Add(label2);
            Controls.Add(ToDate);
            Controls.Add(FromDate);
            Controls.Add(button1);
            Controls.Add(DgvInvoices);
            Font = new Font("Changa Medium", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 7, 3, 7);
            Name = "CrudInvoices";
            Text = "CrudInvoices";
            ((System.ComponentModel.ISupportInitialize)DgvInvoices).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView DgvInvoices;
        private Button button1;
        private DateTimePicker FromDate;
        private DateTimePicker ToDate;
        private Label label2;
        private Label label4;
        private Label label5;
        private ComboBox CustomerFilter;
        private Button button2;
        private Label label6;
        private ComboBox StatusFilter;
    }
}