using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Inventory.InventoryCount;
using DAL.Contracts.Repositories;
using Domains.Views.Inventory.InventoryCount;
using Serilog;
using Shared.DTOs.Inventory.InventoryCount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Inventory.InventoryCount
{
    public class VwInventoryCountDetailService : IVwInventoryCountDetailService
    {
        private readonly IRepository<VwInventoryCountDetail> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IDateTimeService _dateTimeService;

        public VwInventoryCountDetailService(
            IRepository<VwInventoryCountDetail> baseRepository,
            IBaseMapper mapper,
            ILogger logger,
            IDateTimeService dateTimeService)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
            _dateTimeService = dateTimeService;
        }

        public async Task<IEnumerable<VwInventoryCountDetailDto>> GetAllAsync(Guid inventoryCountId)
        {
            try
            {
                var entities = await _baseRepository.GetAsync(a => a.InventoryCountId == inventoryCountId);
                var dtos = _mapper.MapList<VwInventoryCountDetail, VwInventoryCountDetailDto>(entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error($"error while getting VwInventoryCountDetail by inventoryCountId {inventoryCountId}");
                throw ex;
            }
        }
    }
}
