using Common.Enumerations.Product;
using Domains.Contracts;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;
using Domains.Entities.Category;
using Domains.Entities.Inventory;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.Organization;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesQuote;
using Domains.Entities.Sales.SalesReturn;
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Domains.Entities.Warehouse.WarehouseTransfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Product
{
    public class TbProduct : BaseEntity, IOrganizationScoped
    {
        public string Title { get; set; } = null!;
        //public string SerialNumber { get; set; } = null!;
        public string? BarCode { get; set; }
        public string? Description { get; set; }
        public string? TermsAndConditions { get; set; }
        public decimal? SalesPrice { get; set; } 
        public decimal? PurchasePrice { get; set; }
        public decimal? ReorderPoint { get; set; }

        // ===== Product Definition =====
        public ProductType ProductType { get; set; }

        public Guid UnitId { get; set; }
        public Guid CategoryId { get; set; } 
        public Guid OrganizationId { get; set; }


        // RelationshIps
        public virtual TbUnit? Unit { get; set; }
        public virtual TbCategory? Category { get; set; }
        public virtual TbOrganization? Organization { get; set; }
        public virtual ICollection<TbInventory> Inventories { get; set; } = new HashSet<TbInventory>();
        public virtual ICollection<TbPurchaseOrderItem> PurchaseOrderItems { get; set; } = new HashSet<TbPurchaseOrderItem>();
        public virtual ICollection<TbWarehouseTransferItem> TransferItems { get; set; } = new HashSet<TbWarehouseTransferItem>();
        public virtual ICollection<TbPurchaseReturnItem> PurchaseReturnItems { get; set; } = new HashSet<TbPurchaseReturnItem>();
        public virtual ICollection<TbPurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new HashSet<TbPurchaseInvoiceItem>();
        public virtual ICollection<TbSalesInvoiceItem> SalesInvoiceItems { get; set; } = new HashSet<TbSalesInvoiceItem>();
        public virtual ICollection<TbInventoryTransaction> InventoryTransaction { get; set; } = new HashSet<TbInventoryTransaction>();
        public virtual ICollection<TbInventoryCountDetail> InventoryCountDetails { get; set; } = new HashSet<TbInventoryCountDetail>();
        public virtual ICollection<TbSalesQuoteItem> SalesQuoteItems { get; set; } = new HashSet<TbSalesQuoteItem>();
        public virtual ICollection<TbSalesReturnItem> SalesReturnItems { get; set; } = new HashSet<TbSalesReturnItem>();
    }
}
