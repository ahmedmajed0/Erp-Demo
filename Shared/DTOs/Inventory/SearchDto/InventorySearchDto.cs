using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory.SearchDto
{
    public class InventorySearchDto : BaseSearchCriteriaModel
    {
        public string? Barcode { get; set; } = "";
        public string? CreatedByEmail { get; set; } = "";
        public Guid? WarehouseId { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? UnitId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
