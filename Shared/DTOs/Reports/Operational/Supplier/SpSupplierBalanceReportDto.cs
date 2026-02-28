using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Reports.Operational.Supplier
{
    public class SpSupplierBalanceReportDto
    {
        public Guid SupplierId { get; set; }
        public string SupplierName { get; set; } = null!;
        public string SupplierCode { get; set; } = null!;
        public decimal OpeningBalance { get; set; }
        public decimal TotalInvoices { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalReturns { get; set; }
        public decimal CurrentBalance { get; set; }
        public int TotalCount { get; set; }
    }
}
