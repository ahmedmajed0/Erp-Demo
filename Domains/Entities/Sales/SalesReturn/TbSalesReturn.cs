using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseReturn;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Customer;
using Domains.Entities.Organization;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Supplier;
using Domains.Entities.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Sales.SalesReturn
{
    public class TbSalesReturn : BaseEntity , IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }

        // 🔗 ربط بالفاتورة الأصلية
        public Guid OriginalInvoiceId { get; set; }

        public Guid CustomerId { get; set; }
        public Guid WarehouseId { get; set; }

        // CustomerSnap shot data
        public string CustomerName { get; set; } = null!;
        public string? CustomerVATNumber { get; set; }

        public DocumentStatus Status { get; set; }
        public InvoiceReturnStatus ReturnStatus { get; set; }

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
        public virtual TbSalesInvoice? OriginalInvoice { get; set; }
        public virtual TbCustomer? Customer { get; set; }
        public virtual TbWarehouse? Warehouse { get; set; }
        public virtual TbOrganization? Organization { get; set; }
        public virtual ICollection<TbSalesReturnUsage> SalesReturnUsages { get; set; } = new HashSet<TbSalesReturnUsage>();
        public virtual ICollection<TbSalesReturnItem> SalesReturnItems { get; set; } = new HashSet<TbSalesReturnItem>();
    }
}
