using BL.Contracts.IMapper;
using BL.Contracts.Services.Warehouse;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Views.Product;
using Domains.Views.Warehouse;
using Resources;
using Serilog;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.DTOs.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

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

        public async Task<IEnumerable<VwWarehouseInventoryDto>> GetAllAsync(Guid productId, Guid OrganizationId)
        {
            try
            {
                if (OrganizationId == Guid.Empty) throw new ArgumentException(ValidationResources.ValueCannotBeNullOrEmpty, nameof(OrganizationId));

                var entities = await _baseRepository.GetAsync(a => a.OrganizationId == OrganizationId && a.ProductId == productId);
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
