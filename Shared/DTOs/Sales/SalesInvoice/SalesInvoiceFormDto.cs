using Shared.DTOs.Customer;
using Shared.DTOs.PaymentTerm;
using Shared.DTOs.Product;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Supplier;
using Shared.DTOs.Tax;
using Shared.DTOs.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SalesInvoice
{
    public class SalesInvoiceFormDto
    {
        public SalesInvoiceDto SalesInvoice { get; set; } = new();

        public IEnumerable<TaxDto> Taxes { get; set; } = new List<TaxDto>();
        public IEnumerable<PaymentTermDto> PaymentTerms { get; set; } = new List<PaymentTermDto>();
        public IEnumerable<WarehouseDto> Warehouses { get; set; } = new List<WarehouseDto>();
        public IEnumerable<CustomerDto> Customers { get; set; } = new List<CustomerDto>();
        public IEnumerable<VwProductDto> Products { get; set; } = new List<VwProductDto>();
    }
}
