using Common.Enumerations.Transfer;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Warehouse.WarehouseTransfer.SearchDto
{
    public class TransferSearchDto : BaseSearchCriteriaModel
    {
        public Guid? SourceId { get; set; }
        public Guid? DestinationId { get; set; }
        public TransferStatus Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
