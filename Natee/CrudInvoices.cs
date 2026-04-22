using Natee.Models;
using Natee.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.ManagerService;

namespace Natee
{
    public partial class CrudInvoices : Form
    {
        int IdOfInvoice = 0;
        public CrudInvoices()
        {
            InitializeComponent();
            LoadData();
            LaodDataInCustomerNameFilterCompo();
            LaodDataInStatusFilterCompo();

            // start with controls disabled until a selectable invoice is chosen
           
        }
        private void LoadData()
        {
            var startDate = FromDate.Value.Date;
            var endDate = ToDate.Value.Date;
            if (startDate > endDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.");
                return;
            }
            // Make endDate inclusive for the whole day so that filters which compare full DateTime include invoices on the end date
            var endDateInclusive = endDate.AddDays(1).AddTicks(-1);

            // We will always get invoices filtered by customer and date from the service
            string? customerFilter = null;
            if (CustomerFilter.Text != "الكل")
            {
                customerFilter = CustomerFilter.Text;
            }

            var invoices = InvoicesService.GetInvoicesByFilters(customerFilter, startDate, endDateInclusive, null);

            // Now apply status filter in the UI layer to support combined "الديون" (which means both Pending and Partially Paid)
            if (StatusFilter.Text != "الكل")
            {
                var selected = (StatusFilter.Text ?? string.Empty).Trim();
                if (string.Equals(selected, "مدفوع", StringComparison.OrdinalIgnoreCase))
                {
                    invoices = invoices.Where(i =>
                    {
                        var s = (i.PaymentStatus ?? string.Empty).Trim();
                        return string.Equals(s, "Fully Paid", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(s, "مدفوع", StringComparison.OrdinalIgnoreCase);
                    }).ToList();
                }
                else if (string.Equals(selected, "الديون", StringComparison.OrdinalIgnoreCase))
                {
                    invoices = invoices.Where(i =>
                    {
                        var s = (i.PaymentStatus ?? string.Empty).Trim();
                        return string.Equals(s, "Pending", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(s, "Partially Paid", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(s, "غير مدفوع", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(s, "مدفوع جزئياً", StringComparison.OrdinalIgnoreCase);
                    }).ToList();
                }
            }

            DgvInvoices.DataSource = invoices;

            // disable payment controls until a row is selected
           

            if (DgvInvoices.Columns.Count > 0)
            {
                DgvInvoices.Columns["Id"].HeaderText = "رقم الفاتورة";
                DgvInvoices.Columns["CustomerName"].HeaderText = "العميل";
                DgvInvoices.Columns["InvoiceDate"].HeaderText = "تاريخ";
                DgvInvoices.Columns["PreviousDebt"].HeaderText = "الديون";
                DgvInvoices.Columns["currentAmount"].HeaderText = "سعر الفاتورة";
                DgvInvoices.Columns["totalAmount"].HeaderText = "المبلغ الإجمالي";
                DgvInvoices.Columns["PaidAmount"].HeaderText = "المبلغ المدفوع";
                DgvInvoices.Columns["PaymentStatus"].HeaderText = "حالة الفاتورة";


            }

        }
        
        private void LaodDataInStatusFilterCompo()
        {
            // Changed to include "الديون" which represents both "غير مدفوع" and "مدفوع جزئياً"
            var statusList = new List<string> { "الكل", "مدفوع", "الديون" };

            StatusFilter.DataSource = statusList;
        }
        private void LaodDataInCustomerNameFilterCompo()
        {

            var customerNames = InvoicesService.GetAllInvoices()
                .Select(i => i.CustomerName)
                .Distinct()
                .Where(n => !string.IsNullOrEmpty(n))
                .ToList();
            // add option for all
            customerNames.Insert(0, "الكل");
            CustomerFilter.DataSource = customerNames;
        }
        

        private void DgvInvoices_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            IdOfInvoice = Convert.ToInt32(DgvInvoices.Rows[e.RowIndex].Cells["Id"].Value);
            var invoice = InvoicesService.GetInvioceById(IdOfInvoice);
            if (invoice != null)
            {
                var final = invoice.FinalTotal ?? 0m;
                var paid = invoice.PaidAmount ?? 0m;
                var remaining = final - paid;
                

                // disable payment controls if invoice is fully paid
                var s = (invoice.PaymentStatus ?? string.Empty).Trim();
                bool isFullyPaid = string.Equals(s, "Fully Paid", StringComparison.OrdinalIgnoreCase)
                || string.Equals(s, "مدفوع", StringComparison.OrdinalIgnoreCase);

               
            }
            else
            {
              
                IdOfInvoice = 0;
               
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            var startDate = FromDate.Value.Date;
            var endDate = ToDate.Value.Date;
            if (startDate > endDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.");
                return;
            }
            var endDateInclusive = endDate.AddDays(1).AddTicks(-1);

            string? customerFilter = null;
            if (CustomerFilter.Text != "الكل")
            {
                customerFilter = CustomerFilter.Text;
            }

            var invoices = InvoicesService.GetInvoicesByFilters(customerFilter, startDate, endDateInclusive, null);

            if (StatusFilter.Text != "الكل")
            {
                var selected = (StatusFilter.Text ?? string.Empty).Trim();
                if (string.Equals(selected, "مدفوع", StringComparison.OrdinalIgnoreCase))
                {
                    invoices = invoices.Where(i =>
                    {
                        var s = (i.PaymentStatus ?? string.Empty).Trim();
                        return string.Equals(s, "Fully Paid", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(s, "مدفوع", StringComparison.OrdinalIgnoreCase);
                    }).ToList();
                }
                else if (string.Equals(selected, "الديون", StringComparison.OrdinalIgnoreCase))
                {
                    invoices = invoices.Where(i =>
                    {
                        var s = (i.PaymentStatus ?? string.Empty).Trim();
                        return string.Equals(s, "Pending", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(s, "Partially Paid", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(s, "غير مدفوع", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(s, "مدفوع جزئياً", StringComparison.OrdinalIgnoreCase);
                    }).ToList();
                }
            }

            DgvInvoices.DataSource = invoices;
            IdOfInvoice = 0;

            // no selection after refresh -> disable payment controls
            

        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            if (IdOfInvoice == 0)
            {
                ErrorMessageBox.ErrorCustum("يرجى اختيار فاتورة أولاً.");
            }
            else 
            {
                DetailesOfInvoices detailsForm = new DetailesOfInvoices();
                detailsForm.IdOfInvoice = IdOfInvoice;
                detailsForm.ShowDialog();
            }

        }
    }
}
