using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Reports.Operational.SearchDtos
{
    public class PurchaseReportSearchDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? SupplierId { get; set; }
    }
}
