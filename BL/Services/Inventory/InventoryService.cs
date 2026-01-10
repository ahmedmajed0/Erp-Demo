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
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesReturn;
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
        private readonly IInventoryTransactionService _inventoryTransactionService;


        public InventoryService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IClientService clientService,
            IOrganizationService organizationService,
            IInventoryTransactionService inventoryTransactionService)
            : base(unitOfWork.TableRepository<TbInventory>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _clientService = clientService;
            _organizationService = organizationService;
            _inventoryTransactionService = inventoryTransactionService;
        }

        public async Task<OperationResult> IncreaseQuantityAsync(EditInventoryQuantityDto dto )
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var product = await _unitOfWork.TableRepository<TbProduct>().FindByIdAsync(dto.ProductId);
                var inventory = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.WarehouseId == dto.WarehouseId && a.ProductId == dto.ProductId);
                inventory.AvailableQuantity += dto.Quantity;

                await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(inventory);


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

                await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(transaction);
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

        public async Task<OperationResult> DecreaseQuantityAsync(EditInventoryQuantityDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var product = await _unitOfWork.TableRepository<TbProduct>().FindByIdAsync(dto.ProductId);
                var inventory = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.WarehouseId == dto.WarehouseId && a.ProductId == dto.ProductId);
                inventory.AvailableQuantity -= dto.Quantity;

                await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(inventory);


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

                await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(transaction);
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


        public async Task<PaginatedDataModel<InventoryDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<TbInventory, bool>> filter = x => x.IsDeleted == false;

            // Apply search term if provided
            if (!string.IsNullOrWhiteSpace(criteriaModel.SearchTerm))
            {
                string searchTerm = criteriaModel.SearchTerm.Trim().ToLower();
                filter = x => x.IsDeleted == false;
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
        public async Task<IEnumerable<InventoryDto>> GetAllAsync(Guid prroductId)
        {
            try
            {
                var entities = await _unitOfWork.TableRepository<TbInventory>().GetAsync(a => a.ProductId == prroductId);
                var dtos = _mapper.MapList<TbInventory, InventoryDto>(entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Inventories);
                throw new Exception(string.Format(ValidationResources.GetAllError, ErpResources.Inventories), ex);
            }
        }

        public async Task<InventoryDto> FindByWarehouseIdAsync(Guid warehouseId, Guid productId)
        {
            try
            {
                var entitiy = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.WarehouseId == warehouseId && a.ProductId == productId);
                var dto = _mapper.MapModel<TbInventory, InventoryDto>(entitiy);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Inventories);
                throw new Exception(string.Format(ValidationResources.GetAllError, ErpResources.Inventories), ex);
            }
        }

        public async Task<OperationResult> AddPurchasedItemsToInventoryAsync(Guid warehouseId, List<PurchaseInvoiceItemDto> items)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                foreach (var item in items)
                {
                    var inventory = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.ProductId == item.ProductId && a.WarehouseId == warehouseId);
                    if (inventory != null)
                    {
                        inventory.AvailableQuantity += item.Quantity;
                        await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(inventory);
                    }
                    else
                    {
                        inventory = new TbInventory
                        {
                            ProductId = item.ProductId,
                            WarehouseId = warehouseId,
                            AvailableQuantity = item.Quantity
                        };
                        await _unitOfWork.TableRepository<TbInventory>().CreateAsync(inventory);
                    }

                    var transactionRefrenceCode = await _inventoryTransactionService.GenerateNextReferenceCodeAsync(item.ProductId, warehouseId);
                    var transaction = new TbInventoryTransaction
                    {
                        ProductId = item.ProductId,
                        WarehouseId = warehouseId,
                        Quantity = item.Quantity,
                        RunningBalance = inventory.AvailableQuantity,
                        Type = TransactionType.PurchaseInvoice,
                        CostPerUnit = item.UnitPrice,
                        ReferenceCode = transactionRefrenceCode
                    };
                    await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(transaction);
                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(NotifiAndAlertsResources.SavedSuccessfully);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error while increasing the inventory for purchase invoice ");
                throw new Exception("Error while increasing the inventory for purchase invoice ", ex);
            }
        }

        public async Task<OperationResult> DeductReturnedItemsToInventoryAsync(Guid warehouseId, List<PurchaseReturnItemDto> items)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                foreach (var item in items)
                {
                    var inventory = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.ProductId == item.ProductId && a.WarehouseId == warehouseId);
                    if (inventory != null)
                    {
                        inventory.AvailableQuantity -= item.ReturnedQuantity;
                        await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(inventory);
                    }
                    else
                    {
                        throw new Exception("No Inventory exists for this product");
                    }

                    var transactionRefrenceCode = await _inventoryTransactionService.GenerateNextReferenceCodeAsync(item.ProductId, warehouseId);
                    var transaction = new TbInventoryTransaction
                    {
                        ProductId = item.ProductId,
                        WarehouseId = warehouseId,
                        Quantity = item.ReturnedQuantity,
                        RunningBalance = inventory.AvailableQuantity,
                        Type = TransactionType.PurchaseReturn,
                        CostPerUnit = item.UnitPrice,
                        ReferenceCode = transactionRefrenceCode
                    };
                    await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(transaction);
                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(NotifiAndAlertsResources.SavedSuccessfully);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error while increasing the inventory for purchase invoice ");
                throw new Exception("Error while increasing the inventory for purchase invoice ", ex);
            }
        }

        public async Task<OperationResult> DeductSalesItemsFromInventoryAsync(Guid warehouseId, List<SalesInvoiceItemDto> items)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                foreach (var item in items)
                {
                    var inventory = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.ProductId == item.ProductId && a.WarehouseId == warehouseId);
                    if (inventory != null)
                    {
                        if(inventory.AvailableQuantity < item.Quantity)
                            return OperationResult.FailureResult("The inventory dont have enough items to sale ");

                        inventory.AvailableQuantity -= item.Quantity;
                        await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(inventory);
                    }
                    else
                    {
                        throw new Exception("No Inventory exists for this product");
                    }

                    var transactionRefrenceCode = await _inventoryTransactionService.GenerateNextReferenceCodeAsync(item.ProductId, warehouseId);
                    var transaction = new TbInventoryTransaction
                    {
                        ProductId = item.ProductId,
                        WarehouseId = warehouseId,
                        Quantity = item.Quantity,
                        RunningBalance = inventory.AvailableQuantity,
                        Type = TransactionType.Sales,
                        CostPerUnit = item.UnitPrice,
                        ReferenceCode = transactionRefrenceCode
                    };
                    await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(transaction);
                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(NotifiAndAlertsResources.SavedSuccessfully);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error while decreasing the inventory for sales invoice ");
                throw new Exception("Error while decreasing the inventory for sales invoice ", ex);
            }
        }

        public async Task<OperationResult> AddReturnedSalesItemsToInventoryAsync(Guid warehouseId, List<SalesReturnItemDto> items)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                foreach (var item in items)
                {
                    var inventory = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.ProductId == item.ProductId && a.WarehouseId == warehouseId);
                    if (inventory != null)
                    {
                        inventory.AvailableQuantity += item.ReturnedQuantity;
                        await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(inventory);
                    }
                    else
                    {
                        inventory = new TbInventory
                        {
                            ProductId = item.ProductId,
                            WarehouseId = warehouseId,
                            AvailableQuantity = item.ReturnedQuantity
                        };
                        await _unitOfWork.TableRepository<TbInventory>().CreateAsync(inventory);
                    }

                    var transactionRefrenceCode = await _inventoryTransactionService.GenerateNextReferenceCodeAsync(item.ProductId, warehouseId);
                    var transaction = new TbInventoryTransaction
                    {
                        ProductId = item.ProductId,
                        WarehouseId = warehouseId,
                        Quantity = item.ReturnedQuantity,
                        RunningBalance = inventory.AvailableQuantity,
                        Type = TransactionType.PurchaseInvoice,
                        CostPerUnit = item.UnitPrice,
                        ReferenceCode = transactionRefrenceCode
                    };
                    await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(transaction);
                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(NotifiAndAlertsResources.SavedSuccessfully);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error while increasing the inventory for purchase invoice ");
                throw new Exception("Error while increasing the inventory for purchase invoice ", ex);
            }
        }
    }
}
