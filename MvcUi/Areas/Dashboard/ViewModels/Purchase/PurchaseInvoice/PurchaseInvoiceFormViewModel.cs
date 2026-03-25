using Shared.DTOs.PaymentTerm;
using Shared.DTOs.Product;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Supplier;
using Shared.DTOs.Tax;
using Shared.DTOs.Warehouse;

namespace Ui.Areas.Dashboard.ViewModels.Purchase.PurchaseInvoice
{
    public class PurchaseInvoiceFormViewModel
    {
        public PurchaseInvoiceDto PurchaseInvoice { get; set; } = new();

        public IEnumerable<TaxDto> Taxes { get; set; } = new List<TaxDto>();
        public IEnumerable<PaymentTermDto> PaymentTerms { get; set; } = new List<PaymentTermDto>();
        public IEnumerable<WarehouseDto> Warehouses { get; set; } = new List<WarehouseDto>();
        public IEnumerable<SupplierDto> Suppliers { get; set; } = new List<SupplierDto>();
        public IEnumerable<VwProductDto> Products { get; set; } = new List<VwProductDto>();
    }
}
