using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.PaymentTerm;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Supplier;
using Domains.Entities.SupplierPaymentVoucher;
using Domains.Entities.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Purchase.PurchaseOrder
{
    public class TbPurchaseOrder : BaseEntity, IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid SupplierId { get; set; }
        public DocumentStatus Status { get; set; }
        public DateTime IssueDateUtc { get; set; }
        public DateTime DueDateUtc { get; set; }
        public string ReferenceCode { get; set; } = null!;
        public string? Description { get; set; }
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
