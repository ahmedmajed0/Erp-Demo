using Shared.DTOs.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Inventory
{
    public interface IVwInventoryProductService
    {
        Task<VwInventoryProductDto> FindAsync(Guid warehouseId, Guid productId, Guid organizationId);
    }
}
