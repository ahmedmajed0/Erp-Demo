using Common.Enumerations.Transfer;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Warehouse.WarehouseTransfer
{
    public class TbWarehouseTransfer : BaseEntity, IOrganizationScoped
    {
        public string TransferNumber { get; set; } = null!;
        public Guid SourceId { get; set; }
        public Guid DestinationId { get; set; }
        public decimal Quantity { get; set; }
        public DateTime TransferDateUTC { get; set; }
        public Guid OrganizationId { get; set; }
        public TransferStatus Status { get; set; }

        //Relationships
        public virtual TbWarehouse? Source { get; set; }
        public virtual TbWarehouse? Destination { get; set; }
        public virtual TbOrganization? Organization { get; set; }
        public virtual ICollection<TbWarehouseTransferItem> TransferItems { get; set; } = new HashSet<TbWarehouseTransferItem>();
    }
}
