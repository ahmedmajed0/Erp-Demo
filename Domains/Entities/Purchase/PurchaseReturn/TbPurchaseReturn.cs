using Common.Enumerations.Purchase.PurchaseReturn;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Supplier;
using Domains.Entities.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Purchase.PurchaseReturn
{
    public class TbPurchaseReturn : BaseEntity, IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }

        // 🔗 ربط بالفاتورة الأصلية
        public Guid OriginalInvoiceId { get; set; }

        public Guid SupplierId { get; set; }
        public Guid WarehouseId { get; set; }

        // SupplierSnap shot data
        public string SupplierName { get; set; } = null!;
        public string? SupplierVATNumber { get; set; }
        public string SupplierReferenceCode { get; set; } = null!; // SUP-0001

        public InvoiceReturnStatus Status { get; set; }

        public DateTime ReturnDateUtc { get; set; }
        public string ReferenceCode { get; set; } = null!; // PR-2024-001

        public string? Reason { get; set; } // سبب الإرجاع
        public string? Notes { get; set; }

        // المبالغ (كلها سالبة!)
        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }

        /// <summary>
        /// الرصيد المتاح من المرتجع والذي لم يتم تخصيصه بعد
        /// ينقص عند استخدامه في: (تسوية فواتير - استرداد نقدي - أي استخدام آخر)
        /// Available return credit balance that hasn't been allocated yet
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
