using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Organization;
using BL.Services.Base;
using Common.Enumerations.Inventory;
using DAL.Contracts.Repositories;
using DAL.Contracts.UnitOfWork;
using DAL.Models;
using Domains.Entities.Inventory;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.Purchase.PurchaseInvoice;
using Resources;
using Serilog;
using Shared.DTOs.Inventory;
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

    public class InventoryTransactionService : BaseService<TbInventoryTransaction, InventoryTransactionDto>, IInventoryTransactionService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;


        public InventoryTransactionService(
            ILogger logger,
            IBaseMapper mapper,
            IClientService clientService,
            IOrganizationService organizationService,
            IUnitOfWork unitOfWork)
            : base(unitOfWork.TableRepository<TbInventoryTransaction>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<PaginatedDataModel<InventoryTransactionDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel)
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

            var inventories = await _unitOfWork.TableRepository<TbInventoryTransaction>().GetPageAsync(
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
                var entities = await _unitOfWork.TableRepository<TbInventoryTransaction>().GetAsync(a =>  a.ProductId == prroductId);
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
                var lastTransaction = (await _unitOfWork.TableRepository<TbInventoryTransaction>().GetAsync(a => a.ProductId == productId && a.WarehouseId == warehouseId))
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

        public async Task<OperationResult> AddOpeningBalanceTransactionAsync(
            Guid productId,
            Guid warehouseId,
            decimal quantity,
            decimal unitCost)
        {
            if (quantity <= 0)
                return OperationResult.FailureResult("Quantity must be greater than zero");

            if (unitCost < 0)
                return OperationResult.FailureResult("Unit cost cannot be negative");

            try
            {

                await _unitOfWork.BeginTransactionAsync();

                var inventoryRepo =  _unitOfWork.TableRepository<TbInventory>();

                // ===== 1. البحث عن المخزون الحالي =====
                var existingInventory = await inventoryRepo.FindAsync(
                    i => i.ProductId == productId &&
                         i.WarehouseId == warehouseId &&
                         i.IsDeleted == false
                );

                decimal currentBalance = 0;

                if (existingInventory == null)
                {
                    // ===== 2. إنشاء مخزون جديد =====
                    existingInventory = new TbInventory
                    {
                        ProductId = productId,
                        WarehouseId = warehouseId,
                        OpeningBalance = quantity,
                        AvailableQuantity = quantity
                    };

                    await inventoryRepo.CreateAsync(existingInventory);
                }
                else
                {
                    // ===== 3. تحديث المخزون الموجود =====
                    currentBalance = existingInventory.AvailableQuantity;
                    existingInventory.OpeningBalance += quantity;
                    existingInventory.AvailableQuantity += quantity;

                    await inventoryRepo.UpdateAsync(existingInventory);
                }

                // ===== 4. إنشاء الـ Transaction Record =====
                var referenceCode = await GenerateNextReferenceCodeAsync(productId, warehouseId);
                decimal newRunningBalance = currentBalance + quantity;

                var transaction = new TbInventoryTransaction
                {
                    ProductId = productId,
                    WarehouseId = warehouseId,
                    Type = InventoryTransactionType.OpeningBalance, 
                    Quantity = quantity,
                    CostPerUnit = unitCost,
                    ReferenceCode = referenceCode,
                    RunningBalance = newRunningBalance,
                    CreatedDateUtc = DateTime.UtcNow
                };

                await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(transaction);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error adding opening balance transaction");
                return OperationResult.FailureResult("Failed to add opening balance");
            }
        }
        public async Task<string> GenerateNextReferenceCodeAsync(Guid productId, Guid warehouseId)
        {
            var prefix = "TRN-";

            var existing = (await _unitOfWork.TableRepository<TbInventoryTransaction>().GetAsync(a => a.ProductId == productId && a.WarehouseId == warehouseId))
                    .OrderByDescending(t => t.CreatedDateUtc)
                    .FirstOrDefault();

            int nextNumber = 1;
            if (existing != null && !string.IsNullOrWhiteSpace(existing.ReferenceCode))
            {
                var parts = existing.ReferenceCode.Split('-');
                if (parts.Length >= 2 && int.TryParse(parts.Last(), out int parsed))
                {
                    nextNumber = parsed + 1;
                }
            }

            return $"TRN-{nextNumber:D4}";
        }

    }
}
