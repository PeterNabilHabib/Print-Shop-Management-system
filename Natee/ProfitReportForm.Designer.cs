namespace Natee
{
    partial class ProfitReportForm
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
            DgvCash = new DataGridView();
            FromDate = new DateTimePicker();
            ToDate = new DateTimePicker();
            label6 = new Label();
            btnLoad = new Button();
            label2 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)DgvCash).BeginInit();
            SuspendLayout();
            // 
            // DgvCash
            // 
            DgvCash.AllowUserToAddRows = false;
            DgvCash.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.ForeColor = Color.Black;
            DgvCash.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            DgvCash.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvCash.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            DgvCash.DefaultCellStyle = dataGridViewCellStyle2;
            DgvCash.Location = new Point(338, 131);
            DgvCash.Name = "DgvCash";
            DgvCash.ReadOnly = true;
            DgvCash.RightToLeft = RightToLeft.Yes;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.NullValue = "ـــــــــ";
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            DgvCash.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            DgvCash.Size = new Size(926, 423);
            DgvCash.TabIndex = 50;
            // 
            // FromDate
            // 
            FromDate.DropDownAlign = LeftRightAlignment.Right;
            FromDate.Location = new Point(884, 26);
            FromDate.MinDate = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            FromDate.Name = "FromDate";
            FromDate.Size = new Size(324, 42);
            FromDate.TabIndex = 55;
            // 
            // ToDate
            // 
            ToDate.DropDownAlign = LeftRightAlignment.Right;
            ToDate.Location = new Point(884, 74);
            ToDate.MinDate = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            ToDate.Name = "ToDate";
            ToDate.Size = new Size(324, 42);
            ToDate.TabIndex = 56;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(634, 573);
            label6.Name = "label6";
            label6.Size = new Size(244, 39);
            label6.TabIndex = 61;
            label6.Text = "اجمالي الكاش لليوم المحدد ";
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.ControlDark;
            btnLoad.FlatAppearance.BorderColor = Color.FromArgb(192, 192, 255);
            btnLoad.FlatAppearance.MouseDownBackColor = Color.Blue;
            btnLoad.FlatAppearance.MouseOverBackColor = Color.FromArgb(128, 128, 255);
            btnLoad.Font = new Font("Changa", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(668, 45);
            btnLoad.Name = "btnLoad";
            btnLoad.RightToLeft = RightToLeft.Yes;
            btnLoad.Size = new Size(124, 58);
            btnLoad.TabIndex = 63;
            btnLoad.Text = "تحميل";
            btnLoad.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(1220, 30);
            label2.Name = "label2";
            label2.Size = new Size(43, 39);
            label2.TabIndex = 57;
            label2.Text = "من";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(1220, 80);
            label4.Name = "label4";
            label4.Size = new Size(44, 39);
            label4.TabIndex = 58;
            label4.Text = "إلى";
            // 
            // ProfitReportForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1371, 749);
            Controls.Add(btnLoad);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(ToDate);
            Controls.Add(FromDate);
            Controls.Add(DgvCash);
            Font = new Font("Changa Medium", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 8, 4, 8);
            Name = "ProfitReportForm";
            Text = "DayReport";
            ((System.ComponentModel.ISupportInitialize)DgvCash).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DgvCash;
        private DateTimePicker FromDate;
        private DateTimePicker ToDate;
        private Label label6;
        private Button btnLoad;
        private Label label2;
        private Label label4;
    }
}