using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Customer;
using Domains.Entities.CustomerPaymentVoucher;
using Domains.Entities.Organization;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesReturn;
using Domains.Entities.Supplier;
using Domains.Entities.SupplierPaymentVoucher;
using Domains.Entities.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Sales.SalesInvoice
{
    public class TbSalesInvoice : BaseEntity, IOrganizationScoped
    {
        // ===== Multi-Tenant =====
        public Guid OrganizationId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid CustomerId { get; set; }

        // CustomerSnap shot data
        public string CustomerName { get; set; } = null!;
        public string? CustomerVATNumber { get; set; }

        public DocumentStatus Status { get; set; }
        public DateTime IssueDateUtc { get; set; }
        public DateTime DueDateUtc { get; set; }
        public DateTime SupplyDateUtc { get; set; }
        public string ReferenceCode { get; set; } = null!;
        public Guid? ConvertedFromSalesQuoteId { get; set; }      // Link to original SQ
        public string? Description { get; set; }
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }
        public decimal RemainingAmountToPay { get; set; }
        public PaymentStatus PaymentStatus { get; set; }

        //Relations
        public virtual TbCustomer? Customer { get; set; }
        public virtual TbOrganization? Organization { get; set; }
        public virtual TbWarehouse? Warehouse { get; set; }
        public virtual ICollection<TbSalesInvoiceItem> SalesInvoiceItems { get; set; } = new HashSet<TbSalesInvoiceItem>();
        public virtual ICollection<TbCustomerPaymentVoucherItem> CustomerPaymentVoucherItems { get; set; } = new HashSet<TbCustomerPaymentVoucherItem>();

        public virtual ICollection<TbSalesReturn> SalesReturns { get; set; } = new HashSet<TbSalesReturn>();
    }
}
