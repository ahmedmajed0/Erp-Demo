using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Reports.Operational.Stock
{
    public class VwStockReportKPIDto
    {

        // === INVENTORY STATUS (Critical!) ===
        public int TotalProducts { get; set; }

        public int ProductsOutOfStock { get; set; }
        public int ProductsLowStock { get; set; }

        // === FINANCIAL VALUATION (Important!) ===
        public decimal StockAtPurchasePrice { get; set; }

        public decimal StockAtSalesPrice { get; set; }
        public decimal StockGrossMargin { get; set; }

        // === ALERTS (Actionable!) ===
        public decimal EstimatedReorderCost { get; set; }

    }
}
