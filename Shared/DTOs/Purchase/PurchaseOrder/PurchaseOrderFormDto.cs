using Shared.DTOs.Supplier;
using Shared.DTOs.Tax;
using Shared.DTOs.Warehouse;
using Shared.PaymentTerm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseOrder
{
    public class PurchaseOrderFormDto
    {
        public PurchaseOrderDto PurchaseOrder { get; set; } = new();
        public List<PurchaseOrderItemDto> Items { get; set; } = new();

        public IEnumerable<TaxDto> Taxes { get; set; } = new List<TaxDto>();
        public IEnumerable<PaymentTermDto> PaymentTerms { get; set; } = new List<PaymentTermDto>();
        public IEnumerable<WarehouseDto> Warehouses { get; set; } = new List<WarehouseDto>();
        public IEnumerable<SupplierDto> Suppliers { get; set; } = new List<SupplierDto>();
    }
}
