using Common.Enumerations.Inventory;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory.SearchDto
{
    public class InventoryCountSearchDto : BaseSearchCriteriaModel
    {
        public Guid? WarehouseId { get; set; }
        public Guid? GainAccountId { get; set; }
        public Guid? LossAccountId { get; set; }
        public InventoryCountType? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
