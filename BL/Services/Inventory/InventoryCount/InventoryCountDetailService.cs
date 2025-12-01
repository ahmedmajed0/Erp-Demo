using BL.Contracts.IMapper;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Inventory.InventoryCount;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Inventory.InventoryCount;
using Serilog;
using Shared.DTOs.Inventory.InventoryCount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Inventory.InventoryCount
{
    public class InventoryCountDetailService : BaseService<TbInventoryCountDetail, InventoryCountDetailDto>, IInventoryCountDetailService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITableRepository<TbInventoryCountDetail> _baseRepository;

        public InventoryCountDetailService(
            ILogger logger,
            IBaseMapper mapper,
            ITableRepository<TbInventoryCountDetail> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
        }

        public async Task<List<InventoryCountDetailDto>> GetByInventoryCountId(Guid id)
        {
            try
            {
                var entities = (await _baseRepository.GetAsync(a => a.InventoryCountId == id));
                return _mapper.MapList<TbInventoryCountDetail, InventoryCountDetailDto>(entities).ToList();
            }
            catch (Exception ex)
            {
                _logger.Error("Error while geeting list of Inventory count items");
                throw;
            }
        }
    }
}
