using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Reports.Operational.Purchase
{
    public class SpTopReturnedProductsBySupplier
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductCode { get; set; } = null!;
        public string UnitOfMeasure { get; set; } = null!;
        public Guid SupplierId { get; set; }
        public string SupplierName { get; set; } = null!;
        public string SupplierReferenceCode { get; set; } = null!;
        public string? SupplierVATNumber { get; set; }
        public int ReturnCount { get; set; }
        public int TotalReturnedQuantity { get; set; }
        public decimal TotalReturnValue { get; set; }
    }
}
