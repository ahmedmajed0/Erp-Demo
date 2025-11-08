using Domains.Entities.Base;
using Domains.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Warehouse.WarehouseTransfer
{
    public class TbWarehouseTransferItem : BaseEntity
    {
        public Guid TransferId { get; set; }
        public Guid ProductId { get; set; }
        public decimal Quantity { get; set; }

        // Relationships
        public virtual TbProduct? Product { get; set; }
        public virtual TbWarehouseTransfer? WarehouseTransfer { get; set; }
    }
}
