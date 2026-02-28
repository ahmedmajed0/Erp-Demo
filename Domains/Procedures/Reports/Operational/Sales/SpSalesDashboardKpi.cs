using Domains.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Reports.Operational.Sales
{
    public class SpSalesDashboardKpi 
    {
        public Guid OrganizationId { get; set; }

        // === SALES SUMMARY ===
        public decimal TotalSales { get; set; }       // SUM(NetTotal) من الفواتير
        public decimal TotalReturns { get; set; }     // SUM(NetTotal) من المرتجعات
        public decimal NetSales { get; set; }         // TotalSales - TotalReturns
        public decimal OutstandingAmount { get; set; } // المبالغ المتبقية عند العملاء
        public int TotalInvoices { get; set; }        // عدد الفواتير
    }
}
