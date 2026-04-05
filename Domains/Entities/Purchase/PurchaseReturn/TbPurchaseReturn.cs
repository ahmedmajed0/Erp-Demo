using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseReturn;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.Supplier;
using Domains.Entities.Warehouse;

namespace Domains.Entities.Purchase.PurchaseReturn
{
    public class TbPurchaseReturn : BaseEntity, IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }

        // Original Purchase Invoice
        public Guid OriginalInvoiceId { get; set; }

        public Guid SupplierId { get; set; }
        public Guid WarehouseId { get; set; }

        // SupplierSnap shot data
        public string SupplierName { get; set; } = null!;
        public string? SupplierVATNumber { get; set; }
        public string SupplierReferenceCode { get; set; } = null!; // SUP-0001

        public DocumentStatus Status { get; set; }
        public InvoiceReturnStatus ReturnStatus { get; set; }

        public DateTime ReturnDateUtc { get; set; }
        public string ReferenceCode { get; set; } = null!; 

        public string? Reason { get; set; } 
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }

        /// <summary>
        /// The available return credit balance that has not yet been allocated.
        /// It decreases when used in: (invoice settlements, cash refunds, or any other usage).
        /// </summary>
        public decimal AvailableBalance { get; set; }


        // Relations
        public virtual TbPurchaseInvoice? OriginalInvoice { get; set; }
        public virtual TbSupplier? Supplier { get; set; }
        public virtual TbWarehouse? Warehouse { get; set; }
        public virtual TbOrganization? Organization { get; set; }
        public virtual ICollection<TbPurchaseReturnUsage> PurchaseReturnUsages { get; set; } = new HashSet<TbPurchaseReturnUsage>();
        public virtual ICollection<TbPurchaseReturnItem> PurchaseReturnItems { get; set; } = new HashSet<TbPurchaseReturnItem>();
    }
}
