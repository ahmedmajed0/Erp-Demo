using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Inventory.InventoryCount;
using BL.Services.Base;
using Common.Enumerations.Inventory;
using DAL.Contracts.UnitOfWork;
using DocumentFormat.OpenXml.Spreadsheet;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Inventory;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.Product;
using Domains.Entities.Warehouse;
using Domains.Views.Inventory;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Warehouse;
using Shared.GeneralModels.ResultModels;
using System.Security.AccessControl;
using System.Text.RegularExpressions;

namespace BL.Services.Inventory.InventoryCount
{
    public class InventoryCountService : BaseService<TbInventoryCount, InventoryCountDto>, IInventoryCountService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeService _dateTimeService;
        private readonly IVwInventoryProductService _vwInventoryProductService;
        private readonly IInventoryTransactionService _inventoryTransactionService;

        public InventoryCountService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IVwInventoryProductService vwInventoryProductService,
            IInventoryTransactionService inventoryTransactionService,
            IDateTimeService dateTimeService)
            : base(unitOfWork.TableRepository<TbInventoryCount>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _vwInventoryProductService = vwInventoryProductService;
            _inventoryTransactionService = inventoryTransactionService;
            _dateTimeService = dateTimeService;
        }

        public async Task<OperationResult> CreateDraftAsync(InventoryCountFormDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto.InventoryCount == null) throw new ArgumentNullException(nameof(dto.InventoryCount));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));
            if (organizationId == Guid.Empty) throw new ArgumentException(ErpResources.OrganizationNotFound, nameof(organizationId));

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                dto.InventoryCount.CountDateUtc = dto.InventoryCount.CountDateUtc.ToUniversalTime();
                var inventoryCountEntity = _mapper.MapModel<InventoryCountDto, TbInventoryCount>(dto.InventoryCount);

                // Generate reference code: #INV-YY-#### (sequence per year)
                var year = (dto.InventoryCount.CountDateUtc == default ? DateTime.UtcNow : dto.InventoryCount.CountDateUtc).Year;
                inventoryCountEntity.ReferenceCode = await GenerateNextReferenceCodeAsync(year);

                var result = await _unitOfWork.TableRepository<TbInventoryCount>().CreateAsync(inventoryCountEntity, userId);

                if (dto.Items.Count > 0)
                {
                    var itemsEntities = _mapper.MapList<InventoryCountDetailDto, TbInventoryCountDetail>(dto.Items);

                    foreach (var item in itemsEntities)
                    {
                        var productInventory = await _vwInventoryProductService.FindAsync(dto.InventoryCount.WarehouseId, item.ProductId, organizationId);
                        if (productInventory != null)
                        {
                            item.InventoryCountId = result.Id;
                            item.SystemQty = productInventory.AvailableQuantity;
                            item.UnitCost = productInventory.PurchasePrice;
                            item.TotalValue = (item.SystemQty - item.ActualQty) * item.UnitCost;
                        }
                    }

                    await _unitOfWork.TableRepository<TbInventoryCountDetail>().AddRangeAsync(itemsEntities, userId);
                }

                await _unitOfWork.CommitAsync();

                return new OperationResult
                {
                    Id = result.Id,
                    Success = result.Success,
                    Message = result.Success ? ErpResources.InventoryCountCreatedSuccessfully : ErpResources.InventoryCountCreationFailed,
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                throw new Exception($"Error in {nameof(CreateAsync)}: {ex.Message}", ex);
            }
        }

        private async Task<string> GenerateNextReferenceCodeAsync(int year)
        {
            // YY two digits
            var yearSuffix = (year % 100).ToString("D2");
            var prefix = $"#INV-{yearSuffix}-";

            // Get last reference for this year
            var existing = (await _unitOfWork.TableRepository<TbInventoryCount>()
                .GetAsync(a => a.IsDeleted == false && a.ReferenceCode.StartsWith(prefix)))
                .OrderByDescending(t => t.CreatedDateUtc)
                .FirstOrDefault();

            int nextNumber = 1;
            if (existing != null && !string.IsNullOrWhiteSpace(existing.ReferenceCode))
            {
                var parts = existing.ReferenceCode.Split('-');
                if (parts.Length >= 3 && int.TryParse(parts.Last(), out int parsed))
                {
                    nextNumber = parsed + 1;
                }
            }

            return $"#INV-{yearSuffix}-{nextNumber:D4}"; // e.g., #INV-25-0001
        }

        public async Task<OperationResult> CreateAndApproveAsync(InventoryCountFormDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto.InventoryCount == null) throw new ArgumentNullException(nameof(dto.InventoryCount));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));
            if (organizationId == Guid.Empty) throw new ArgumentException(ErpResources.OrganizationNotFound, nameof(organizationId));

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // before approve check if it is created or not
                var existsInventoryCount = await _unitOfWork.TableRepository<TbInventoryCount>().FindByIdAsync(dto.InventoryCount.Id);
                if (existsInventoryCount != null)
                {
                    var approveResult = await ApproveAsync(existsInventoryCount.Id, userId);
                    if (!approveResult.Success)
                    {
                        return new OperationResult
                        {
                            Success = false,
                            Message = ErpResources.InventoryCountApprovalFailed,
                        };
                    }
                }
                else
                {
                    // Thats mean the InventoryCount doesn't created yet  so create it first
                    dto.InventoryCount.Status = InventoryCountType.Approved; // this will create it with ststus approved not draft
                    var createResult = await CreateDraftAsync(dto, organizationId, userId);

                    // then approve it
                    await ApproveAsync(createResult.Id, userId);
                }

                await _unitOfWork.CommitAsync();

                return new OperationResult
                {
                    Success = true,
                    Message = ErpResources.InventoryCountApprovedSuccessfully,
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                throw new Exception($"Error in {nameof(CreateAsync)}: {ex.Message}", ex);
            }
        }
        public async Task<OperationResult> UpdateDraftAsync(InventoryCountFormDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto.InventoryCount == null) throw new ArgumentNullException(nameof(dto.InventoryCount));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));
            if (organizationId == Guid.Empty) throw new ArgumentException(ErpResources.OrganizationNotFound, nameof(organizationId));

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var oldInventoryCount = await _unitOfWork.TableRepository<TbInventoryCount>().FindAsyncNoTracking( a => a.Id == dto.InventoryCount.Id);
                if (oldInventoryCount != null && oldInventoryCount.Status == InventoryCountType.Approved)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = ErpResources.CannotEditInventoryCount,
                    };
                }

                // Make Sure that the status is draft
                dto.InventoryCount.Status = InventoryCountType.Draft;
                dto.InventoryCount.CountDateUtc = dto.InventoryCount.CountDateUtc.ToUniversalTime();

                var inventoryCountEntity = _mapper.MapModel<InventoryCountDto, TbInventoryCount>(dto.InventoryCount);
                var result = await _unitOfWork.TableRepository<TbInventoryCount>().UpdateAsync(inventoryCountEntity, userId);

                var newItemsEntities = _mapper.MapList<InventoryCountDetailDto, TbInventoryCountDetail>(dto.Items);
                var oldItemsEntities = await _unitOfWork.TableRepository<TbInventoryCountDetail>().GetAsync(a => a.InventoryCountId == inventoryCountEntity.Id);

                // loop on old and check if it exists in new or not if not exist remove it
                foreach (var old in oldItemsEntities)
                {
                    if (!newItemsEntities.Any(a => a.Id == old.Id))
                        await _unitOfWork.TableRepository<TbInventoryCountDetail>().DeleteAsync(old.Id, userId);
                }

                // loop on new and check if it exists in old or not if not exist add it
                foreach (var newItem in newItemsEntities)
                {
                    if (!oldItemsEntities.Any(a => a.Id == newItem.Id))
                    {
                        var productInventory = await _vwInventoryProductService.FindAsync(dto.InventoryCount.WarehouseId, newItem.ProductId, organizationId);
                        if (productInventory != null)
                        {
                            newItem.InventoryCountId = inventoryCountEntity.Id;
                            newItem.SystemQty = productInventory.AvailableQuantity;
                            newItem.UnitCost = productInventory.PurchasePrice;
                            newItem.TotalValue = (newItem.SystemQty - newItem.ActualQty) * newItem.UnitCost;

                            await _unitOfWork.TableRepository<TbInventoryCountDetail>().CreateAsync(newItem, userId);
                        }
                    }
                }

                await _unitOfWork.CommitAsync();

                return new OperationResult
                {
                    Success = result.Success,
                    Message = result.Success ? ErpResources.InventoryCountCreatedSuccessfully : ErpResources.InventoryCountCreationFailed,
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                throw new Exception($"Error in {nameof(CreateAsync)}: {ex.Message}", ex);
            }
        }


        public async Task<OperationResult> ApproveAsync(Guid inventoryCountId, Guid userId)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var inventoryCount = await _unitOfWork.TableRepository<TbInventoryCount>().FindByIdAsync(inventoryCountId);

                if (inventoryCount == null)
                {
                    throw new Exception("Error not found inventory count");
                }
                else if (inventoryCount != null && inventoryCount.Status == InventoryCountType.Approved)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = ErpResources.InventoryCountAlreadyApproved,
                    };
                }

                if(inventoryCount?.Status == InventoryCountType.Draft)
                {
                    inventoryCount.Status = InventoryCountType.Approved;
                    inventoryCount.ApprovedDateUTC = DateTime.UtcNow;
                    inventoryCount.ApprovedBy = userId;
                    var updateResult = await _unitOfWork.TableRepository<TbInventoryCount>().UpdateAsync(inventoryCount, userId);
                }

                // get details to update inventory
                var detailsItems = await _unitOfWork.TableRepository<TbInventoryCountDetail>().GetAsync(a => a.InventoryCountId == inventoryCount.Id);
                foreach (var item in detailsItems)
                {
                    var productInventory = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.WarehouseId == inventoryCount.WarehouseId && a.ProductId == item.ProductId);
                    if (productInventory != null)
                    {
                        decimal quantityDifference = item.SystemQty - item.ActualQty;
                        if (quantityDifference != 0)
                        {
                            // Update the inventory quantity
                            productInventory.AvailableQuantity = item.ActualQty;
                            await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(productInventory, userId);

                            //get next transaction refrence
                            var lastTransaction = await _inventoryTransactionService.GetLastTransactionDataAsync(item.ProductId, inventoryCount.WarehouseId);
                            // Log the inventory transaction
                            var inventoryTransaction = new TbInventoryTransaction
                            {
                                WarehouseId = inventoryCount.WarehouseId,
                                ProductId = item.ProductId,
                                Quantity = quantityDifference,
                                Type = TransactionType.InventoryCountAdjustment,
                                ReferenceCode = lastTransaction.NextTransactionReferenceCode,
                                CostPerUnit = item.UnitCost,
                            };
                            await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(inventoryTransaction, userId);
                        }
                    }
                }

                //To Do : Add Accounting Entry


                await _unitOfWork.CommitAsync();
                return new OperationResult
                {
                    Success = true,
                    Message = ErpResources.InventoryCountApprovedSuccessfully,
                };

            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                throw new Exception($"Error in {nameof(ApproveAsync)}: {ex.Message}", ex);
            }
        }

        public async Task<OperationResult> InventoryCountHandlerAsync(InventoryCountFormDto dto, Guid organizationId, Guid userId, string submitAction)
        {
            try
            {
                var isNew = dto.InventoryCount.Id == Guid.Empty;
                OperationResult result;

                if (isNew)
                {
                    // New inventory count
                    if (string.Equals(submitAction, "approve", StringComparison.OrdinalIgnoreCase))
                    {
                        result = await CreateAndApproveAsync(dto, organizationId, userId);
                    }
                    else
                    {
                        result = await CreateDraftAsync(dto, organizationId, userId);
                    }
                }
                else
                {
                    // Existing draft
                    if (string.Equals(submitAction, "approve", StringComparison.OrdinalIgnoreCase))
                    {
                        result = await CreateAndApproveAsync(dto, organizationId, userId);
                    }
                    else
                    {
                        result = await UpdateDraftAsync(dto, organizationId, userId);
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.Error("Error while subimit InventoryCount", ex);
                throw new Exception("Error while subimit InventoryCount", ex);
            }

        }


        public async Task<InventoryCountFormDto> FindWithDetailsByIdAsyn(Guid? id, Guid organizationId)
        {
            InventoryCountFormDto inventoryCountFormDto = new InventoryCountFormDto();

            // in case of edit
            if(id != Guid.Empty && id != null)
            {
                var inventoryCountEntitiy = await _unitOfWork.TableRepository<TbInventoryCount>().FindByIdAsync((Guid)id);
                var itemsEntitis = await _unitOfWork.TableRepository<TbInventoryCountDetail>().GetAsync(a => a.InventoryCountId == inventoryCountEntitiy.Id);


                inventoryCountEntitiy.CountDateUtc = await _dateTimeService.ConvertToLocalAsync(inventoryCountEntitiy.CountDateUtc);

                inventoryCountFormDto.InventoryCount = _mapper.MapModel<TbInventoryCount, InventoryCountDto>(inventoryCountEntitiy);
                inventoryCountFormDto.Items = _mapper.MapList<TbInventoryCountDetail, InventoryCountDetailDto>(itemsEntitis).ToList();
            }

            var warehouses = await _unitOfWork.TableRepository<TbWarehouse>().GetAsync(a => a.OrganizationId == organizationId);
            var accounts = await _unitOfWork.TableRepository<TbChartOfAccount>().GetAsync(a => a.OrganizationId == organizationId);

            inventoryCountFormDto.Warehouses = _mapper.MapList<TbWarehouse, WarehouseDto>(warehouses);
            inventoryCountFormDto.Accounts = _mapper.MapList<TbChartOfAccount, ChartOfAccountDto>(accounts);

            return inventoryCountFormDto;

        }
    }
}
