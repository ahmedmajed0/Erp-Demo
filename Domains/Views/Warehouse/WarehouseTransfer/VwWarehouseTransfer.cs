using Common.Enumerations.Transfer;
using Domains.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Views.Warehouse.WarehouseTransfer
{
    public class VwWarehouseTransfer : IOrganizationScoped
    {
        //Transfer data
        public Guid TransferId { get; set; }
        public Guid OrganizationId { get; set; }
        public string TransferNumber { get; set; } = null!;
        public DateTime TransferDateUTC { get; set; }
        public bool IsDeleted { get; set; }
        public TransferStatus Status { get; set; }
        public DateTime CreatedDateUtc { get; set; }

        // source warehouse data
        public Guid SourceId { get; set; }
        public string SourceNameAr { get; set; } = null!;
        public string SourceNameEn { get; set; } = null!;

        // destination warehouse data
        public Guid DestinationId { get; set; }
        public string DestinationNameAr { get; set; } = null!;
        public string DestinationNameEn { get; set; } = null!;

        // Created by user data
        public string CreatedByEmail { get; set; } = null!;

    }
}
