using BL.Contracts.Services.Base;
using Domains.Entities.Inventory.InventoryCount;
using Shared.DTOs.Inventory.InventoryCount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Inventory.InventoryCount
{
    public interface IInventoryCountDetailService : IBaseService<TbInventoryCountDetail, InventoryCountDetailDto>
    {
        Task<List<InventoryCountDetailDto>> GetByInventoryCountId(Guid id);
    }
}
