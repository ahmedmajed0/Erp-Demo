using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Supplier.SearchDto
{
    public class SupplierSearchDto : BaseSearchCriteriaModel
    {
        public Guid OrganizationId { get; set; }
        public bool? OverdueOnly { get; set; }
    }
}
