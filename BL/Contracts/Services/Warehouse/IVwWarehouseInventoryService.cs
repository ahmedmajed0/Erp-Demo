using DAL.Models;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.DTOs.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Warehouse
{
    public interface IVwWarehouseInventoryService
    {
        Task<IEnumerable<VwWarehouseInventoryDto>> GetAllAsync(Guid productId, Guid OrganizationId);
    }
}
