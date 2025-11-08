using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Organization;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Entities.Inventory;
using Resources;
using Serilog;
using Shared.DTOs.Inventory;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Inventory
{

    public class InventoryTransactionService : BaseService<TbInventoryTransaction, InventoryTransactionDto>, IInventoryTransactionService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITableRepository<TbInventoryTransaction> _baseRepository;


        public InventoryTransactionService(
            ILogger logger,
            IBaseMapper mapper,
            IClientService clientService,
            IOrganizationService organizationService,
            ITableRepository<TbInventoryTransaction> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
        }


        public async Task<bool> SaveAsync(InventoryTransactionDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                var entity = _mapper.MapModel<InventoryTransactionDto, TbInventoryTransaction>(dto);
                var result = await _baseRepository.SaveAsync(entity, userId);
                return result.Success;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Inventories);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Inventories), ex);
            }
        }

        public async Task<bool> CreateAsync(InventoryTransactionDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                var entity = _mapper.MapModel<InventoryTransactionDto, TbInventoryTransaction>(dto);
                var result = await _baseRepository.CreateAsync(entity, userId);
                return result.Success;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.InventoryMovement);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.InventoryMovement), ex);
            }
        }

        public async Task<bool> UpdateAsync(InventoryTransactionDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                var entity = _mapper.MapModel<InventoryTransactionDto, TbInventoryTransaction>(dto);
                var result = await _baseRepository.UpdateAsync(entity, userId);
                return result.Success;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.InventoryMovement);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.InventoryMovement), ex);
            }
        }

        public async Task<PaginatedDataModel<InventoryTransactionDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel, Guid organizationId)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<TbInventoryTransaction, bool>> filter = x =>  x.IsDeleted == false;

            // Apply search term if provided
            if (!string.IsNullOrWhiteSpace(criteriaModel.SearchTerm))
            {
                string searchTerm = criteriaModel.SearchTerm.Trim().ToLower();
                filter = x =>  x.IsDeleted == false;
            }

            var inventories = await _baseRepository.GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

            var inventoriesDtos = _mapper.MapList<TbInventoryTransaction, InventoryTransactionDto>(inventories.Items);
            // Pass all required parameters to constructor
            return new PaginatedDataModel<InventoryTransactionDto>(
                inventoriesDtos,
                inventories.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }
        public async Task<IEnumerable<InventoryTransactionDto>> GetAllAsync(Guid prroductId)
        {
            try
            {
                var entities = await _baseRepository.GetAsync(a =>  a.ProductId == prroductId);
                var dtos = _mapper.MapList<TbInventoryTransaction, InventoryTransactionDto>(entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.InventoryMovement);
                throw new Exception(string.Format(ValidationResources.GetAllError, ErpResources.InventoryMovement), ex);
            }
        }

        public async Task<LastInventoryTransactionDto> GetLastTransactionDataAsync(Guid productId, Guid warehouseId)
        {
            try
            {
                var lastTransaction = (await _baseRepository.GetAsync(a => a.ProductId == productId && a.WarehouseId == warehouseId))
                    .OrderByDescending(t => t.CreatedDateUtc)
                    .FirstOrDefault();

                int nextNumber = 1;
                decimal runningBalance = 0m;
                if (lastTransaction != null && lastTransaction.ReferenceCode.StartsWith("TRN-"))
                {
                    var numberPart = lastTransaction.ReferenceCode.Split('-').Last();
                    if (int.TryParse(numberPart, out int parsed))
                    {
                        nextNumber = parsed + 1;
                        runningBalance = lastTransaction.RunningBalance;
                    }
                }

                return new LastInventoryTransactionDto
                {
                    NextTransactionReferenceCode = $"TRN-{nextNumber:D4}", // TRN-0001, TRN-0002 ...
                    NextNumber = nextNumber,
                    LastRunningBalance = runningBalance
                };  

            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.InventoryMovement);
                throw new Exception(string.Format(ValidationResources.GetAllError, ErpResources.InventoryMovement), ex);
            }
        }

    }
}
