using Common.Enumerations.Product;
using Resources;
using Resources.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.DTOs.Product
{
    public class VwProductDto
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
        public Guid? UnitId { get; set; }
        public string? UnitTitleAr { get; set; }
        public string? UnitTitleEn { get; set; }
        public string? Unit
        => ResourceManager.CurrentLanguage == Language.Arabic ? UnitTitleAr : UnitTitleEn;

        // Category properties
        public Guid? CategoryId { get; set; }
        public string? CategoryTitleAr { get; set; }
        public string? CategoryTitleEn { get; set; }
        public string? Category
        => ResourceManager.CurrentLanguage == Language.Arabic ? CategoryTitleAr : CategoryTitleEn;

        // Organization properties
        public Guid OrganizationId { get; set; }
        public string OrganizationName { get; set; } = null!;

        // Inventory summary properties
        public decimal TotalAvailableQuantity { get; set; }
        public decimal TotalOpeningBalance { get; set; }
        public int NumberOfInventories { get; set; }

    }
}
