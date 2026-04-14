using Common.Enumerations.Product;
using Domains.Entities.Base;
using Domains.Entities.Category;
using Domains.Entities.Inventory;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Unit;
using Domains.Entities.Warehouse.WarehouseTransfer;

namespace Domains.Entities.Product
{
    public class TbProduct : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string? BarCode { get; set; }
        public string? Description { get; set; }
        public decimal? SalesPrice { get; set; } 
        public decimal? PurchasePrice { get; set; }
        public decimal? ReorderPoint { get; set; }
        public ProductType ProductType { get; set; }
        public Guid UnitId { get; set; }
        public Guid CategoryId { get; set; } 


        // RelationshIps
        public virtual TbUnit? Unit { get; set; }
        public virtual TbCategory? Category { get; set; }
        public virtual ICollection<TbInventory> Inventories { get; set; } = new HashSet<TbInventory>();
        public virtual ICollection<TbPurchaseOrderItem> PurchaseOrderItems { get; set; } = new HashSet<TbPurchaseOrderItem>();
        public virtual ICollection<TbWarehouseTransferItem> TransferItems { get; set; } = new HashSet<TbWarehouseTransferItem>();
        public virtual ICollection<TbPurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new HashSet<TbPurchaseInvoiceItem>();
        public virtual ICollection<TbInventoryTransaction> InventoryTransaction { get; set; } = new HashSet<TbInventoryTransaction>();
    }
}
