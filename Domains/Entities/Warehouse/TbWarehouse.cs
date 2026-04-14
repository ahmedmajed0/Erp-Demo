using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;
using Domains.Entities.Inventory;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;

namespace Domains.Entities.Warehouse
{
    public class TbWarehouse : BaseEntity 
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string? Address { get; set; }
        public string? City { get; set; }
        public Guid AccountId { get; set; }

        // Relationships
        public virtual TbChartOfAccount? ChartOfAccount { get; set; }
        public virtual ICollection<TbInventory> Inventories { get; set; } = new HashSet<TbInventory>();
        public virtual ICollection<TbPurchaseOrder> PurchaseOrders { get; set; } = new HashSet<TbPurchaseOrder>();
        public virtual ICollection<TbPurchaseInvoice> PurchaseInvoices { get; set; } = new HashSet<TbPurchaseInvoice>();
        public virtual ICollection<TbInventoryTransaction> InventoryTransaction { get; set; } = new HashSet<TbInventoryTransaction>();
    }
}
