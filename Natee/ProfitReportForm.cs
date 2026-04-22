using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Natee.Services;

namespace Natee
{
    public partial class ProfitReportForm : Form
    {
        public ProfitReportForm()
        {
            InitializeComponent();

            // wire up button click
            btnLoad.Click += BtnLoad_Click;

            // set sensible defaults
            FromDate.Value = DateTime.Today;
            // If ToDate control exists, set it; otherwise ignore
            if (this.Controls.ContainsKey("ToDate"))
                ToDate.Value = DateTime.Today;

            // load initial data for selected date range (or single date)
            if (this.Controls.ContainsKey("ToDate"))
                DReportLoad(FromDate.Value.Date, ToDate.Value.Date);
            else
                DReportLoad(FromDate.Value.Date);
        }

        private void BtnLoad_Click(object? sender, EventArgs e)
        {
            if (this.Controls.ContainsKey("ToDate"))
            {
                var from = FromDate.Value.Date;
                var to = ToDate.Value.Date;
                if (from > to)
                {
                    MessageBox.Show("تأكد أن تاريخ البداية أصغر أو يساوي تاريخ النهاية.", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DReportLoad(from, to);
            }
            else
            {
                DReportLoad(FromDate.Value.Date);
            }
        }

        private void DReportLoad(DateTime date)
        {
            try
            {
                // get total cash for the date
                decimal cash = ProfitReportService.GetCashReport(date);

                // prepare a simple data table with date and total
                var table = new DataTable();
                table.Columns.Add("التاريخ", typeof(string));
                table.Columns.Add("الحصالة", typeof(decimal));

                table.Rows.Add(date.ToString("yyyy-MM-dd"), cash);

                DgvCash.DataSource = table;

                // optionally adjust column formatting
                if (DgvCash.Columns.Count >= 2)
                {
                    DgvCash.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    DgvCash.Columns[1].DefaultCellStyle.Format = "N2";
                    DgvCash.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل بيانات التقرير: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DReportLoad(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var list = ProfitReportService.GetDailyCashTotals(fromDate, toDate);

                var table = new DataTable();
                table.Columns.Add("التاريخ", typeof(string));
                table.Columns.Add("الحصالة", typeof(decimal));

                foreach (var item in list)
                {
                    table.Rows.Add(item.Date.ToString("yyyy-MM-dd"), item.Cash);
                }

                DgvCash.DataSource = table;

                if (DgvCash.Columns.Count >= 2)
                {
                    DgvCash.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    DgvCash.Columns[1].DefaultCellStyle.Format = "N2";
                    DgvCash.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل بيانات التقرير: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}








































