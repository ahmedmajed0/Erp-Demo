using Domains.Contracts;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;
using Domains.Entities.Inventory;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.Organization;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesQuote;
using Domains.Entities.Sales.SalesReturn;
using Domains.Entities.Warehouse.WarehouseTransfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Warehouse
{
    public class TbWarehouse : BaseEntity , IOrganizationScoped
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string? Address { get; set; }
        public string? City { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid AccountId { get; set; }

        // Relationships
        public virtual TbOrganization? Organization { get; set; }
        public virtual TbChartOfAccount? ChartOfAccount { get; set; }
        public virtual ICollection<TbInventory> Inventories { get; set; } = new HashSet<TbInventory>();
        public virtual ICollection<TbInventoryCount> InventoryCounts { get; set; } = new HashSet<TbInventoryCount>();
        public virtual ICollection<TbWarehouseTransfer> SourceTransferes { get; set; } = new HashSet<TbWarehouseTransfer>();
        public virtual ICollection<TbPurchaseReturn> PurchaseReturns { get; set; } = new HashSet<TbPurchaseReturn>();
        public virtual ICollection<TbPurchaseOrder> PurchaseOrders { get; set; } = new HashSet<TbPurchaseOrder>();
        public virtual ICollection<TbPurchaseInvoice> PurchaseInvoices { get; set; } = new HashSet<TbPurchaseInvoice>();
        public virtual ICollection<TbSalesInvoice> SalesInvoices { get; set; } = new List<TbSalesInvoice>();
        public virtual ICollection<TbSalesQuote> SalesQuotes { get; set; } = new List<TbSalesQuote>();
        public virtual ICollection<TbWarehouseTransfer> DestinationTransferes { get; set; } = new HashSet<TbWarehouseTransfer>();
        public virtual ICollection<TbInventoryTransaction> InventoryTransaction { get; set; } = new HashSet<TbInventoryTransaction>();
        public virtual ICollection<TbSalesReturn> SalesReturns { get; set; } = new HashSet<TbSalesReturn>();
    }
}
