using BL.Contracts.IMapper;
using BL.Contracts.Services.Inventory;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Views.Inventory;
using Domains.Views.Product;
using Resources;
using Serilog;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.SearchDto;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Inventory
{
    public class VwInventoryTransactionService : IVwInventoryTransactionService
    {
        private readonly IRepository<VwInventoryTransaction> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwInventoryTransactionService(
            IRepository<VwInventoryTransaction> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<PaginatedDataModel<VwInventoryTransactionDto>> GetPageAsync(InventorySearchDto searchModel, Guid organizationId)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<VwInventoryTransaction, bool>> filter = x => x.OrganizationId == organizationId &&  x.IsDeleted == false;

            // Search specifically in ProductName field


            // Search specifically in BarCode field
            if (!string.IsNullOrWhiteSpace(searchModel.Barcode))
            {
                var barcodeTerm = searchModel.Barcode.Trim().ToLower();
                filter = filter.And(x => x.BarCode != null && x.BarCode.ToLower().Contains(barcodeTerm));
            }

            if (!string.IsNullOrWhiteSpace(searchModel.CreatedByEmail))
            {
                var barcodeTerm = searchModel.CreatedByEmail.Trim().ToLower();
                filter = filter.And(x => x.CreatedByEmail != null && x.CreatedByEmail.ToLower().Contains(barcodeTerm));
            }

            // Other filters
            if (searchModel.ProductId.HasValue)
            {
                filter = filter.And(x => x.ProductId == searchModel.ProductId.Value);
            }

            if (searchModel.WarehouseId.HasValue)
            {
                filter = filter.And(x => x.WarehouseId == searchModel.WarehouseId.Value);
            }

            if (searchModel.WarehouseId.HasValue)
            {
                filter = filter.And(x => x.WarehouseId == searchModel.WarehouseId.Value);
            }

            if (searchModel.CategoryId.HasValue)
            {
                filter = filter.And(x => x.CategoryId == searchModel.CategoryId.Value);
            }

            if (searchModel.UnitId.HasValue)
            {
                filter = filter.And(x => x.UnitId == searchModel.UnitId.Value);
            }
            if (searchModel.StartDate.HasValue)
            {
                var dateFromLocal = searchModel.StartDate.Value.Date; // start of day
                var dateFromUTC = dateFromLocal.ToUniversalTime();
                filter = filter.And(x => x.CreatedDateUtc >= dateFromUTC);
            }
            if (searchModel.EndDate.HasValue)
            {
                var dateToLocal = searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1); // end of day
                var dateToUTC = dateToLocal.ToUniversalTime();
                filter = filter.And(x => x.CreatedDateUtc <= dateToUTC);
            }


            var transactions = await _baseRepository.GetPageAsync(
                searchModel.PageNumber,
                searchModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

            var transactionDtos = _mapper.MapList<VwInventoryTransaction, VwInventoryTransactionDto>(transactions.Items);

            return new PaginatedDataModel<VwInventoryTransactionDto>(
                transactionDtos,
                transactions.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize);
        }

        public async Task<IEnumerable<VwInventoryTransactionDto>> GetLast10Async(Guid productId, Guid organizationId)
        {
            BaseSearchCriteriaModel searchModel = new BaseSearchCriteriaModel();

            // Base filter for active entities
            Expression<Func<VwInventoryTransaction, bool>> filter = x => x.ProductId == productId && x.IsDeleted == false;
            var transactions = await _baseRepository.GetPageAsync(
                searchModel.PageNumber,
                searchModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

            var transactionDtos = _mapper.MapList<VwInventoryTransaction, VwInventoryTransactionDto>(transactions.Items);

            return transactionDtos;
        }
        public async Task<IEnumerable<VwInventoryTransactionDto>> GetAllAsync(Guid productId)
        {
            try
            {
                if (productId == Guid.Empty) throw new ArgumentException(ValidationResources.ValueCannotBeNullOrEmpty, nameof(productId));

                var entities = await _baseRepository.GetAsync(a => a.ProductId == productId);
                var dtos = _mapper.MapList<VwInventoryTransaction, VwInventoryTransactionDto>(entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.InventoryMovement);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.InventoryMovement), ex);
            }
        }

        public async Task<VwInventoryTransactionDto> FindByIdAsync(Guid productId)
        {
            var product = await _baseRepository.FindAsync(p => p.ProductId == productId && p.IsDeleted == false);
            return _mapper.MapModel<VwInventoryTransaction, VwInventoryTransactionDto>(product);
        }
    }
}
