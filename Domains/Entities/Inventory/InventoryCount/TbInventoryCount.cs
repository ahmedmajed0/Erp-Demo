using Common.Enumerations.Inventory;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;
using Domains.Entities.Product;
using Domains.Entities.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Inventory.InventoryCount
{
    public class TbInventoryCount : BaseEntity
    {
        public Guid WarehouseId { get; set; }
        public Guid GainAccountId { get; set; }           // Revenue account for surplus quantities
        public Guid LossAccountId { get; set; }           // Cost account for shortage quantities
        public DateTime CountDateUtc { get; set; }                      // Inventory count date
        public InventoryCountType Status { get; set; }            
        public string? Notes { get; set; }
        public string ReferenceCode { get; set; } = null!;  // #INV-25-0000
        public Guid? ApprovedBy { get; set; }
        public DateTime? ApprovedDateUTC { get; set; }


        public virtual TbWarehouse? Warehouse { get; set; }
        public virtual TbChartOfAccount? GainAccount { get; set; }
        public virtual TbChartOfAccount? LossAccount { get; set; }
        public virtual ICollection<TbInventoryCountDetail> InventoryCountDetails { get; set; } = new HashSet<TbInventoryCountDetail>();

    }
}
