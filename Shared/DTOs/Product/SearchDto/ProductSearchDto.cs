using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Product.SearchDto
{
    public class ProductSearchDto : BaseSearchCriteriaModel
    {
        public string? ProductName { get; set; } = "";
        public string? Barcode { get; set; } = "";
        public Guid? CategoryId { get; set; }
        public Guid? UnitId { get; set; }
        public Guid OrganizationId { get; set; }
        public bool? IsService { get; set; } = null;
        public bool LowStockOnly { get; set; } = false;
    }
}
