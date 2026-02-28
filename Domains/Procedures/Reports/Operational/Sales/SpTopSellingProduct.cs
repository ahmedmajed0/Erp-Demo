using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Reports.Operational.Sales
{
    public class SpTopSellingProduct
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;

        // المبيعات
        public decimal TotalQuantitySold { get; set; }
        public decimal TotalSales { get; set; }

        // المرتجعات
        public decimal TotalQuantityReturned { get; set; }
        public decimal TotalReturns { get; set; }

        // الصافي
        public decimal NetQuantity { get; set; }
        public decimal NetSales { get; set; }

        // النسب
        public decimal ReturnPercentage { get; set; }

        // إضافي
        public int InvoiceCount { get; set; }
    }
}
