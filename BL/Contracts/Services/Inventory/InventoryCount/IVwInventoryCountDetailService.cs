using DAL.Models;
using Domains.Views.Inventory.InventoryCount;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Inventory.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Inventory.InventoryCount
{
    public interface IVwInventoryCountDetailService
    {
        Task<IEnumerable<VwInventoryCountDetailDto>> GetAllAsync(Guid inventoryCountId);
    }
}
