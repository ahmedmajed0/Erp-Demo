using Domains.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Views.Reports.Operational.Stock
{
    public class VwStockReportKPI : IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }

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
