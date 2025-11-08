using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Warehouse;
using BL.Services.Base;
using Common.Enumerations.Inventory;
using DAL.Contracts.Repositories;
using DAL.Contracts.UnitOfWork;
using DAL.Models;
using DAL.UnitOfWork;
using Domains.Entities.Inventory;
using Domains.Entities.Product;
using Domains.Entities.Warehouse;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Resources;
using Serilog;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.SearchDto;
using Shared.DTOs.Warehouse;
using Shared.GeneralModels.ResultModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Inventory
{

    public class InventoryService : BaseService<TbInventory, InventoryDto>, IInventoryService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClientService _clientService;
        private readonly IOrganizationService _organizationService;


        public InventoryService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IClientService clientService,
            IOrganizationService organizationService)
            : base(unitOfWork.TableRepository<TbInventory>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _clientService = clientService;
            _organizationService = organizationService;
        }


        public async Task<bool> SaveAsync(InventoryDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                dto.OrganizationId = organizationId;
                var entity = _mapper.MapModel<InventoryDto, TbInventory>(dto);
                var result = await _unitOfWork.TableRepository<TbInventory>().SaveAsync(entity, userId);
                return result.Success;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Inventories);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Inventories), ex);
            }
        }

        public async Task<bool> CreateAsync(InventoryDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                dto.OrganizationId = organizationId;
                var entity = _mapper.MapModel<InventoryDto, TbInventory>(dto);
                var result = await _unitOfWork.TableRepository<TbInventory>().CreateAsync(entity, userId);
                return result.Success;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Inventories);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Inventories), ex);
            }
        }

        public async Task<bool> UpdateAsync(InventoryDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                var entity = _mapper.MapModel<InventoryDto, TbInventory>(dto);
                var result = await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(entity, userId);
                return result.Success;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Inventories);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Inventories), ex);
            }
        }

        public async Task<OperationResult> IncreaseQuantityAsync(EditInventoryQuantityDto dto, Guid organizationId, Guid userId)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var product = await _unitOfWork.TableRepository<TbProduct>().FindByIdAsync(dto.ProductId);
                var inventory = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.WarehouseId == dto.WarehouseId && a.ProductId == dto.ProductId);
                inventory.AvailableQuantity += dto.Quantity;

                await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(inventory, userId);


                var lastTransaction = (await _unitOfWork.TableRepository<TbInventoryTransaction>().GetAsync(a => a.ProductId == dto.ProductId && a.WarehouseId == dto.WarehouseId))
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

                var transaction = new TbInventoryTransaction
                {
                    ProductId = dto.ProductId,
                    WarehouseId = dto.WarehouseId,
                    Quantity = dto.Quantity,
                    RunningBalance = runningBalance +  dto.Quantity,
                    Type = TransactionType.ManualAdding,
                    CostPerUnit = product.PurchasePrice ?? 0,
                    ReferenceCode = $"TRN-{nextNumber:D4}" // TRN-0001, TRN-0002 ...
                };

                await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(transaction, userId);
                await _unitOfWork.CommitAsync();
                return new OperationResult
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.SavedSuccessfully,
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, ErpResources.Inventories);
                throw new Exception(string.Format(ErpResources.increaseQuantityError, ErpResources.Inventories), ex);
            }
        }

        public async Task<OperationResult> DecreaseQuantityAsync(EditInventoryQuantityDto dto, Guid organizationId, Guid userId)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var product = await _unitOfWork.TableRepository<TbProduct>().FindByIdAsync(dto.ProductId);
                var inventory = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.WarehouseId == dto.WarehouseId && a.ProductId == dto.ProductId);
                inventory.AvailableQuantity -= dto.Quantity;

                await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(inventory, userId);


                var lastTransaction = (await _unitOfWork.TableRepository<TbInventoryTransaction>().GetAsync(a => a.ProductId == dto.ProductId && a.WarehouseId == dto.WarehouseId))
                .OrderByDescending(t => t.CreatedDateUtc)
                .FirstOrDefault();

                int nextNumber = 1;
                decimal runningBalance = 0m;
                if (lastTransaction!= null && lastTransaction.ReferenceCode.StartsWith("TRN-"))
                {
                    var numberPart = lastTransaction.ReferenceCode.Split('-').Last();
                    if (int.TryParse(numberPart, out int parsed))
                    {
                        nextNumber = parsed + 1;
                        runningBalance = lastTransaction.RunningBalance;
                    }
                }

                var transaction = new TbInventoryTransaction
                {
                    ProductId = dto.ProductId,
                    WarehouseId = dto.WarehouseId,
                    Quantity = dto.Quantity,
                    RunningBalance = runningBalance - dto.Quantity,
                    Type = TransactionType.ManualRemoving,
                    CostPerUnit = product.PurchasePrice ?? 0,
                    ReferenceCode = $"TRN-{nextNumber:D4}" // TRN-0001, TRN-0002 ...
                };

                await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(transaction, userId);
                await _unitOfWork.CommitAsync();
                return new OperationResult
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.SavedSuccessfully,
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, ErpResources.Inventories);
                throw new Exception(string.Format(ErpResources.increaseQuantityError, ErpResources.Inventories), ex);
            }
        }


        public async Task<PaginatedDataModel<InventoryDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel, Guid organizationId)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<TbInventory, bool>> filter = x => x.OrganizationId == organizationId && x.IsDeleted == false;

            // Apply search term if provided
            if (!string.IsNullOrWhiteSpace(criteriaModel.SearchTerm))
            {
                string searchTerm = criteriaModel.SearchTerm.Trim().ToLower();
                filter = x => x.OrganizationId == organizationId && x.IsDeleted == false;
            }

            var inventories = await _unitOfWork.TableRepository<TbInventory>().GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

            var inventoriesDtos = _mapper.MapList<TbInventory, InventoryDto>(inventories.Items);
            // Pass all required parameters to constructor
            return new PaginatedDataModel<InventoryDto>(
                inventoriesDtos,
                inventories.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }
        public async Task<IEnumerable<InventoryDto>> GetAllAsync(Guid prroductId, Guid organizationId)
        {
            try
            {
                if (organizationId == Guid.Empty) throw new ArgumentException(ValidationResources.ValueCannotBeNullOrEmpty, nameof(organizationId));

                var entities = await _unitOfWork.TableRepository<TbInventory>().GetAsync(a => a.OrganizationId == organizationId && a.ProductId == prroductId);
                var dtos = _mapper.MapList<TbInventory, InventoryDto>(entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Inventories);
                throw new Exception(string.Format(ValidationResources.GetAllError, ErpResources.Inventories), ex);
            }
        }

        public async Task<InventoryDto> FindByWarehouseIdAsync(Guid warehouseId, Guid productId, Guid organizationId)
        {
            try
            {
                if (organizationId == Guid.Empty) throw new ArgumentException(ValidationResources.ValueCannotBeNullOrEmpty, nameof(organizationId));

                var entitiy = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.OrganizationId == organizationId && a.WarehouseId == warehouseId && a.ProductId == productId);
                var dto = _mapper.MapModel<TbInventory, InventoryDto>(entitiy);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Inventories);
                throw new Exception(string.Format(ValidationResources.GetAllError, ErpResources.Inventories), ex);
            }
        }
    }
}
