using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Reports.Operational.Sales
{
    public class SpTopBuyingCustomer
    {
        public Guid CustomerId { get; set; }           // معرف العميل
        public string CustomerName { get; set; } = null!; // اسم العميل
        public decimal TotalSales { get; set; }        // إجمالي المبيعات
        public decimal TotalReturns { get; set; }      // إجمالي المرتجعات
        public decimal NetSales { get; set; }          // صافي المبيعات (TotalSales - TotalReturns)
        public int TotalInvoices { get; set; }         // عدد الفواتير
        public decimal OutstandingAmount { get; set; } // المبلغ المتبقي للعميل
        public decimal AvgInvoiceValue { get; set; }   // متوسط قيمة الفاتورة
    }
}
