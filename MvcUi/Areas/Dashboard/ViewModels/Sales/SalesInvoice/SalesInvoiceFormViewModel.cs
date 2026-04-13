using Shared.DTOs.PaymentTerm;
using Shared.DTOs.Product;
using Shared.DTOs.Sales.Customer;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Tax;
using Shared.DTOs.Warehouse;

namespace Ui.Areas.Dashboard.ViewModels.Sales.SalesInvoice
{
    public class SalesInvoiceFormViewModel
    {
        public SalesInvoiceDto SalesInvoice { get; set; } = new();

        public IEnumerable<TaxDto> Taxes { get; set; } = new List<TaxDto>();
        public IEnumerable<PaymentTermDto> PaymentTerms { get; set; } = new List<PaymentTermDto>();
        public IEnumerable<WarehouseDto> Warehouses { get; set; } = new List<WarehouseDto>();
        public IEnumerable<CustomerDto> Customers { get; set; } = new List<CustomerDto>();
        public IEnumerable<VwProductDto> Products { get; set; } = new List<VwProductDto>();
    }
}
