using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Customer;
using Domains.Entities.Organization;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Sales.SalesQuote
{
    public class TbSalesQuote : BaseEntity, IOrganizationScoped
    {
        // ===== Multi-Tenant =====
        public Guid OrganizationId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid CustomerId { get; set; }

        // CustomerSnap shot data
        public string CustomerName { get; set; } = null!;
        public string? CustomerVATNumber { get; set; }

        public DocumentStatus Status { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public string ReferenceCode { get; set; } = null!;
        public string? Description { get; set; }
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }

        //Relations
        public virtual TbCustomer? Customer { get; set; }
        public virtual TbOrganization? Organization { get; set; }
        public virtual TbWarehouse? Warehouse { get; set; }
        public virtual ICollection<TbSalesQuoteItem> SalesQuoteItems { get; set; } = new HashSet<TbSalesQuoteItem>();

        //public virtual ICollection<TbPurchaseReturn> PurchaseReturns { get; set; } = new HashSet<TbPurchaseReturn>();
        //public virtual ICollection<TbSupplierPaymentVoucherItem> SupplierPaymentVoucherItems { get; set; } = new HashSet<TbSupplierPaymentVoucherItem>();
    }
}
