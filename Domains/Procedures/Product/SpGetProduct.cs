using Common.Enumerations.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Product
{
    public class SpGetProduct
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string BarCode { get; set; } = null!;
        public string? Description { get; set; }
        public decimal SalesPrice { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? ReorderPoint { get; set; }
        public ProductType ProductType { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDateUtc { get; set; }

        // Unit properties
        public Guid UnitId { get; set; }
        public string? UnitTitleAr { get; set; }
        public string? UnitTitleEn { get; set; }

        // Category properties
        public Guid CategoryId { get; set; }
        public string? CategoryTitleAr { get; set; }
        public string? CategoryTitleEn { get; set; }

        public Guid OrganizationId { get; set; }
        public decimal TotalAvailableQuantity { get; set; }
        public int NumberOfInventories { get; set; }

        // For pagination
        public int TotalCount { get; set; }
    }
}
