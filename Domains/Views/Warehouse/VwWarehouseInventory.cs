using Common.Enumerations.Accounting;
using Domains.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Views.Warehouse
{
    public class VwWarehouseInventory : IOrganizationScoped
    {
        public Guid WarehouseId { get; set; }

        public string WarehousesNameAr { get; set; } = null!;

        public string WarehousesNameEn { get; set; } = null!;

        public string? WarehousesAddress { get; set; }

        public string? WarehousesCity { get; set; }


        public Guid OrganizationId { get; set; }

        public Guid InventoryId { get; set; }

        public Guid ProductId { get; set; }

        public decimal AvailableQuantity { get; set; }

    }
}
