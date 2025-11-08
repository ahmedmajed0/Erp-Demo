using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Product
{
    public class ProductDto : BaseDto
    {
        public string Title { get; set; } = null!;
        //public string SerialNumber { get; set; } = null!;
        public string? BarCode { get; set; }
        public string? Description { get; set; }
        public string? TermsAndConditions { get; set; }
        public decimal? SalesPrice { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? ReorderPoint { get; set; }
        public bool IsService { get; set; }
        public Guid UnitId { get; set; }
        public Guid CategoryId { get; set; }
        public Guid OrganizationId { get; set; }
    }
}
