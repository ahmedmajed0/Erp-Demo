using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Reports.Operational.Sales
{
    public class SpSalesDashboardKpiDto
    {
        public decimal TotalSales { get; set; }       // SUM(NetTotal) From invoices
        public decimal TotalReturns { get; set; }     // SUM(NetTotal) From Returns
        public decimal NetSales { get; set; }         // TotalSales - TotalReturns
        public decimal OutstandingAmount { get; set; } // Customers Remainig to pay 
        public int TotalInvoices { get; set; }      
    }
}
