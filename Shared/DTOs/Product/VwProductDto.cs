using Common.Enumerations.Product;
using Resources;
using Resources.Enumerations;

namespace Shared.DTOs.Product
{
    public class VwProductDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string BarCode { get; set; } = null!;
        public decimal SalesPrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public ProductType ProductType { get; set; }
        public bool IsDeleted { get; set; }

        // Unit properties
        public Guid? UnitId { get; set; }
        public string UnitNameAr { get; set; } = null!;
        public string UnitNameEn { get; set; } = null!;
        public string? Unit
        => ResourceManager.CurrentLanguage == Language.Arabic ? UnitNameAr : UnitNameEn;
    }
}
