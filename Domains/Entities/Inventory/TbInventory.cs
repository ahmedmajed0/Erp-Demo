using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Product;
using Domains.Entities.Tax;
using Domains.Entities.Warehouse;
using Domains.Entities.Warehouse.WarehouseTransfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Inventory
{
    public class TbInventory : BaseEntity, IOrganizationScoped
    {
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid OrganizationId { get; set; }
        public decimal AvailableQuantity { get; set; }
        public decimal OpeningBalance { get; set; }

        // Relationshops
        public virtual TbProduct? Product { get; set; }
        public virtual TbWarehouse? Warehouse { get; set; }
        public virtual TbOrganization? Organization { get; set; }
    }
}
