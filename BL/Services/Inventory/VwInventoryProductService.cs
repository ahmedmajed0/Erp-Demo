using BL.Contracts.IMapper;
using BL.Contracts.Services.Inventory;
using DAL.Contracts.Repositories;
using Domains.Views.Inventory;
using Serilog;
using Shared.DTOs.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Inventory
{
    public class VwInventoryProductService : IVwInventoryProductService
    {
        private readonly IRepository<VwInventoryProduct> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwInventoryProductService(
            IRepository<VwInventoryProduct> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<VwInventoryProductDto> FindAsync(Guid warehouseId, Guid productId, Guid organizationId)
        {
            try
            {
                var entity = await _baseRepository.FindAsync(a => a.WarehouseId == warehouseId && a.ProductId == productId &&
                                                                a.OrganizationId == organizationId && !a.IsDeleted);
                if (entity == null)
                    return null!;

                return _mapper.MapModel<VwInventoryProduct, VwInventoryProductDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error in FindAsync: {ex.Message}");
                throw;
            }
        }
    }
}
