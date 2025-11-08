using Common.Enumerations.Accounting;
using Resources;
using Resources.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Warehouse
{
    public class VwWarehouseInventoryDto
    {
        public Guid WarehouseId { get; set; }

        public string WarehousesNameAr { get; set; } = null!;

        public string WarehousesNameEn { get; set; } = null!;
        public string WarehousesName  =>
        ResourceManager.CurrentLanguage == Language.Arabic ? WarehousesNameAr : WarehousesNameEn;

        public string? WarehousesAddress { get; set; }

        public string? WarehousesCity { get; set; }

        public bool IsDeleted { get; set; }

        public Guid OrganizationId { get; set; }

        public Guid AccountId { get; set; }

        public string AccountNameAr { get; set; } = null!;

        public string AccountNameEn { get; set; } = null!;
        public string AccountName =>
        ResourceManager.CurrentLanguage == Language.Arabic ? AccountNameAr : AccountNameEn;

        public string AccountCode { get; set; } = null!;

        public AccountNature AccountNature { get; set; }

        public Guid InventoryId { get; set; }

        public Guid ProductId { get; set; }

        public decimal AvailableQuantity { get; set; }

        public decimal OpeningBalance { get; set; }
    }
}
