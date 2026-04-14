using Domains.Entities.Base;
using Domains.Entities.Product;
using Domains.Entities.Warehouse;

namespace Domains.Entities.Inventory
{
    public class TbInventory : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public decimal AvailableQuantity { get; set; }

        // Relationshops
        public virtual TbProduct? Product { get; set; }
        public virtual TbWarehouse? Warehouse { get; set; }
    }
}
