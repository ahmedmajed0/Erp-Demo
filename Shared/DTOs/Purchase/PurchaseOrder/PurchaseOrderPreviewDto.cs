using Shared.DTOs.Organization;
using Shared.DTOs.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseOrder
{
    public class PurchaseOrderPreviewDto
    {
        public PurchaseOrderDto PurchaseOrder { get; set; } = new();
        public SupplierDto Supplier { get; set; } = new();
        public OrganizationDto Organization { get; set; } = new();
    }
}
