using Common.Enumerations.Tax;
using Domains.Contracts;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesQuote;
using Domains.Entities.Sales.SalesReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Tax
{
    public class TbTax : BaseEntity, IOrganizationScoped
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public decimal Rate { get; set; }
        public TaxType Type { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid AccountId { get; set; }

        // Relationships
        public virtual TbOrganization? Organization { get; set; }
        public virtual TbChartOfAccount? Account { get; set; }
        public virtual ICollection<TbPurchaseReturnItem> PurchaseReturnItems { get; set; } = new HashSet<TbPurchaseReturnItem>();
        public virtual ICollection<TbPurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new HashSet<TbPurchaseInvoiceItem>();
        public virtual ICollection<TbSalesInvoiceItem> SalesInvoiceItems { get; set; } = new HashSet<TbSalesInvoiceItem>();
        public virtual ICollection<TbPurchaseOrderItem> PurchaseOrderItems { get; set; } = new HashSet<TbPurchaseOrderItem>();
        public virtual ICollection<TbSalesQuoteItem> SalesQuoteItems { get; set; } = new HashSet<TbSalesQuoteItem>();
        public virtual ICollection<TbSalesReturnItem> SalesReturnItems { get; set; } = new HashSet<TbSalesReturnItem>();
    }
}
