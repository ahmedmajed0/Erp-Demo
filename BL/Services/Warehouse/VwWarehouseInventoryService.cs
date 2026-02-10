using BL.Contracts.IMapper;
using BL.Contracts.Services.Warehouse;
using DAL.Contracts.Repositories;
using Domains.Views.Warehouse;
using Resources;
using Serilog;
using Shared.DTOs.Warehouse;

namespace BL.Services.Warehouse
{
    public class VwWarehouseInventoryService : IVwWarehouseInventoryService
    {
        private readonly IRepository<VwWarehouseInventory> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwWarehouseInventoryService(
            IRepository<VwWarehouseInventory> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<VwWarehouseInventoryDto>> GetAllAsync(Guid productId)
        {
            try
            {
                var entities = await _baseRepository.GetAsync(a => a.ProductId == productId);
                var dtos = _mapper.MapList<VwWarehouseInventory, VwWarehouseInventoryDto>(entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Products);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Products), ex);
            }
        }
    }
}
