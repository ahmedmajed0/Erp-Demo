using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Purchase.Supplier;
using Domains.Entities.Warehouse;

namespace Domains.Entities.Purchase.PurchaseOrder
{
    public class TbPurchaseOrder : BaseEntity, IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid SupplierId { get; set; }

        // SupplierSnap shot data
        public string SupplierName { get; set; } = null!;
        public string? SupplierVATNumber { get; set; }
        public PurchaseOrderStatus Status { get; set; }
        public DateTime IssueDateUtc { get; set; }
        public DateTime DueDateUtc { get; set; }
        public string ReferenceCode { get; set; } = null!;
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }

        //Relations
        public virtual TbSupplier? Supplier { get; set; }
        public virtual TbOrganization? Organization { get; set; }
        public virtual TbWarehouse? Warehouse { get; set; }
        public virtual ICollection<TbPurchaseOrderItem> PurchaseOrderItems { get; set; } = new HashSet<TbPurchaseOrderItem>();
    }
}
