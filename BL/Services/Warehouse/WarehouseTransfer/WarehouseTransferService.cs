using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Warehouse.WarehouseTransfer;
using BL.Services.Base;
using Common.Enumerations.Inventory;
using Common.Enumerations.Transfer;
using DAL.Contracts.UnitOfWork;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Spreadsheet;
using Domains.Entities.Inventory;
using Domains.Entities.Product;
using Domains.Entities.Warehouse;
using Domains.Entities.Warehouse.WarehouseTransfer;
using Resources;
using Serilog;
using Shared.DTOs.Inventory;
using Shared.DTOs.Product;
using Shared.DTOs.Warehouse.WarehouseTransfer;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Warehouse.WarehouseTransfer
{
    public class WarehouseTransferService : BaseService<TbWarehouseTransfer, WarehouseTransferDto>, IWarehouseTransferService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeService _dateTimeService;
        private readonly IInventoryTransactionService _inventoryTransactionService;

        public WarehouseTransferService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IDateTimeService dateTimeService,
            IInventoryTransactionService inventoryTransactionService)
            : base(unitOfWork.TableRepository<TbWarehouseTransfer>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _dateTimeService = dateTimeService;
            _inventoryTransactionService = inventoryTransactionService;
        }

        public async Task<OperationResult> CreateAsync(WarehouseTransferFormDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                dto.WarehouseTransfer.OrganizationId = organizationId;


                // Get Last Transfer Number
                var lastTansfer = (await _unitOfWork.TableRepository<TbWarehouseTransfer>().GetAsync(a => a.OrganizationId == organizationId && a.IsDeleted == false))
                    .OrderByDescending(t => t.CreatedDateUtc)
                    .FirstOrDefault();

                int nextNumber = 1;
                if (lastTansfer != null && lastTansfer.TransferNumber.StartsWith("TRNS-"))
                {
                    var numberPart = lastTansfer.TransferNumber.Split('-').Last();
                    if (int.TryParse(numberPart, out int parsed))
                        nextNumber = parsed + 1;
                }
                dto.WarehouseTransfer.TransferNumber = $"TRNS-{nextNumber:D4}"; // TRNS-0001, TRNS-0002 ...
                // convert the transfer date to UTC
                dto.WarehouseTransfer.TransferDateUTC = await _dateTimeService.ConvertToUtcAsync(dto.WarehouseTransfer.TransferDateUTC);

                var transfeEntity = _mapper.MapModel<WarehouseTransferDto, TbWarehouseTransfer>(dto.WarehouseTransfer);
                var transfeResult = await _unitOfWork.TableRepository<TbWarehouseTransfer>().CreateAsync(transfeEntity, userId);

                // save transfer items
                var transferesItemsEntities = _mapper.MapList<WarehouseTransferItemDto, TbWarehouseTransferItem>(dto.Items);
                foreach (var item in transferesItemsEntities)
                    item.TransferId = transfeResult.Id;

                await _unitOfWork.TableRepository<TbWarehouseTransferItem>().AddRangeAsync(transferesItemsEntities, userId);

                var sourceWarehouse = await _unitOfWork.TableRepository<TbWarehouse>().FindByIdAsync(dto.WarehouseTransfer.SourceId);
                if (sourceWarehouse == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = ErpResources.WarehouseNotFound,
                    };
                }


                // Check If coure warehouse have enough balance for transfred items
                foreach (var item in dto.Items)
                {
                    var itemInventoryInSource = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.ProductId == item.ProductId && a.WarehouseId == sourceWarehouse.Id && a.IsDeleted == false);

                    if (itemInventoryInSource == null || itemInventoryInSource.AvailableQuantity < item.Quantity)
                    {
                        return new OperationResult
                        {
                            Success = false,
                            Message = ErpResources.InsufficientStockInSourceWarehouse,
                        };
                    }

                    // Deduct from source warehouse
                    itemInventoryInSource.AvailableQuantity -= item.Quantity;
                    await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(itemInventoryInSource, userId);

                    // To get the refrence code for the new transaction
                    var lastSourceTransaction = await _inventoryTransactionService.GetLastTransactionDataAsync(item.ProductId, itemInventoryInSource.Id);

                    // Record inventory transactions
                    var sourceTransaction = new TbInventoryTransaction
                    {
                        Id = Guid.NewGuid(),
                        ProductId = item.ProductId,
                        WarehouseId = sourceWarehouse.Id,
                        Quantity = item.Quantity,
                        RunningBalance = lastSourceTransaction.LastRunningBalance - item.Quantity,
                        Type = TransactionType.TransferOut,
                        ReferenceCode = lastSourceTransaction.NextTransactionReferenceCode, // TRN-0001, TRN-0002 ...
                        CreatedBy = userId,
                        CreatedDateUtc = DateTime.UtcNow
                    };
                    await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(sourceTransaction, userId);

                }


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
                _logger.Error(ex, ErpResources.Product);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Product), ex);
            }
        }
        public async Task<OperationResult> ReceiveAsync(Guid transferId, Guid organizationId, Guid userId)
        {
            // Validate input
            if (transferId == Guid.Empty) throw new ArgumentNullException(nameof(transferId));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var transfer = await _unitOfWork.TableRepository<TbWarehouseTransfer>().FindByIdAsync(transferId);
                if (transfer == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = ErpResources.WarehouseNotFound,
                    };
                }

                if (transfer.Status != TransferStatus.InProgress)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = "Transfer already received or cancelled",
                    };
                }

                transfer.Status = TransferStatus.Received;
                await _unitOfWork.TableRepository<TbWarehouseTransfer>().UpdateAsync(transfer, userId);

                var destinationWarehouse = await _unitOfWork.TableRepository<TbWarehouse>().FindByIdAsync(transfer.DestinationId);
                if (destinationWarehouse == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = ErpResources.WarehouseNotFound,
                    };
                }

                var items = await _unitOfWork.TableRepository<TbWarehouseTransferItem>().GetAsync(a => a.TransferId == transferId && a.IsDeleted == false) ;
                foreach (var item in items)
                {
                    var itemInventoryInDestination = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.ProductId == item.ProductId && a.WarehouseId == destinationWarehouse.Id && a.IsDeleted == false);

                    // Add to destination warehouse
                    if (itemInventoryInDestination == null)
                    {
                        itemInventoryInDestination = new TbInventory
                        {
                            Id = Guid.NewGuid(),
                            ProductId = item.ProductId,
                            WarehouseId = destinationWarehouse.Id,
                            AvailableQuantity = item.Quantity,
                            OrganizationId = organizationId,
                            CreatedBy = userId,
                            CreatedDateUtc = DateTime.UtcNow
                        };
                        await _unitOfWork.TableRepository<TbInventory>().CreateAsync(itemInventoryInDestination, userId);
                    }
                    else
                    {
                        itemInventoryInDestination.AvailableQuantity += item.Quantity;
                        await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(itemInventoryInDestination, userId);
                    }

                    var lastDestinationTransaction = await _inventoryTransactionService.GetLastTransactionDataAsync(item.ProductId, itemInventoryInDestination.Id);

                    var destinationTransaction = new TbInventoryTransaction
                    {
                        Id = Guid.NewGuid(),
                        ProductId = item.ProductId,
                        WarehouseId = destinationWarehouse.Id,
                        Quantity = item.Quantity,
                        RunningBalance = lastDestinationTransaction.LastRunningBalance + item.Quantity,
                        Type = TransactionType.TransferIn,
                        ReferenceCode = lastDestinationTransaction.NextTransactionReferenceCode, // TRN-0001, TRN-0002 ...
                        CreatedBy = userId,
                        CreatedDateUtc = DateTime.UtcNow
                    };
                    await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(destinationTransaction, userId);

                }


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
                _logger.Error(ex, ErpResources.Product);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Product), ex);
            }
        }

        public async Task<OperationResult> CreateAndReceiveAsync(WarehouseTransferFormDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                dto.WarehouseTransfer.OrganizationId = organizationId;

                // Get Last Transfer Number
                var lastTansfer = (await _unitOfWork.TableRepository<TbWarehouseTransfer>().GetAsync(a => a.OrganizationId == organizationId && a.IsDeleted == false))
                    .OrderByDescending(t => t.CreatedDateUtc)
                    .FirstOrDefault();

                int nextNumber = 1;
                if (lastTansfer != null && lastTansfer.TransferNumber.StartsWith("TRNS-"))
                {
                    var numberPart = lastTansfer.TransferNumber.Split('-').Last();
                    if (int.TryParse(numberPart, out int parsed))
                        nextNumber = parsed + 1;
                }
                dto.WarehouseTransfer.TransferNumber = $"TRNS-{nextNumber:D4}"; // TRNS-0001, TRNS-0002 ...
                // convert the transfer date to UTC
                dto.WarehouseTransfer.TransferDateUTC = await _dateTimeService.ConvertToUtcAsync(dto.WarehouseTransfer.TransferDateUTC);

                var transferEntity = _mapper.MapModel<WarehouseTransferDto, TbWarehouseTransfer>(dto.WarehouseTransfer);
                var transfeResult = await _unitOfWork.TableRepository<TbWarehouseTransfer>().CreateAsync(transferEntity, userId);

                // save transfer items
                var transferesItemsEntities = _mapper.MapList<WarehouseTransferItemDto, TbWarehouseTransferItem>(dto.Items);
                foreach (var item in transferesItemsEntities)
                    item.TransferId = transfeResult.Id;

                await _unitOfWork.TableRepository<TbWarehouseTransferItem>().AddRangeAsync(transferesItemsEntities, userId);


                var sourceWarehouse = await _unitOfWork.TableRepository<TbWarehouse>().FindByIdAsync(dto.WarehouseTransfer.SourceId);
                var destinationWarehouse = await _unitOfWork.TableRepository<TbWarehouse>().FindByIdAsync(dto.WarehouseTransfer.DestinationId);

                if(sourceWarehouse == null || destinationWarehouse == null)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = ErpResources.WarehouseNotFound,
                    };
                }

                foreach (var  item in dto.Items)
                {
                    var itemInventoryInSource = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.ProductId == item.ProductId && a.WarehouseId == sourceWarehouse.Id && a.IsDeleted == false);
                    var itemInventoryInDestination = await _unitOfWork.TableRepository<TbInventory>().FindAsync(a => a.ProductId == item.ProductId && a.WarehouseId == destinationWarehouse.Id && a.IsDeleted == false);

                    if (itemInventoryInSource == null || itemInventoryInSource.AvailableQuantity < item.Quantity)
                    {
                        return new OperationResult
                        {
                            Success = false,
                            Message = ErpResources.InsufficientStockInSourceWarehouse,
                        };
                    }

                    // Deduct from source warehouse
                    itemInventoryInSource.AvailableQuantity -= item.Quantity;
                    await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(itemInventoryInSource, userId);

                    // Add to destination warehouse
                    if (itemInventoryInDestination == null)
                    {
                        itemInventoryInDestination = new TbInventory
                        {
                            Id = Guid.NewGuid(),
                            ProductId = item.ProductId,
                            WarehouseId = destinationWarehouse.Id,
                            AvailableQuantity = item.Quantity,
                            OrganizationId = organizationId,
                            CreatedBy = userId,
                            CreatedDateUtc = DateTime.UtcNow
                        };
                        await _unitOfWork.TableRepository<TbInventory>().CreateAsync(itemInventoryInDestination, userId);
                    }
                    else
                    {
                        itemInventoryInDestination.AvailableQuantity += item.Quantity;
                        await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(itemInventoryInDestination, userId);
                    }


                    var lastSourceTransaction = await _inventoryTransactionService.GetLastTransactionDataAsync(item.ProductId, itemInventoryInSource.Id);

                    // Record inventory transactions
                    var sourceTransaction = new TbInventoryTransaction
                    {
                        Id = Guid.NewGuid(),
                        ProductId = item.ProductId,
                        WarehouseId = sourceWarehouse.Id,
                        Quantity = item.Quantity,
                        RunningBalance = lastSourceTransaction.LastRunningBalance - item.Quantity,
                        Type = TransactionType.TransferOut,
                        ReferenceCode = lastSourceTransaction.NextTransactionReferenceCode, // TRN-0001, TRN-0002 ...
                        CreatedBy = userId,
                        CreatedDateUtc = DateTime.UtcNow
                    };
                    await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(sourceTransaction, userId);



                    var lastDestinationTransaction = await _inventoryTransactionService.GetLastTransactionDataAsync(item.ProductId, itemInventoryInDestination.Id);

                    var destinationTransaction = new TbInventoryTransaction
                    {
                        Id = Guid.NewGuid(),
                        ProductId = item.ProductId,
                        WarehouseId = destinationWarehouse.Id,
                        Quantity = item.Quantity,
                        RunningBalance = lastDestinationTransaction.LastRunningBalance + item.Quantity,
                        Type = TransactionType.TransferIn,
                        ReferenceCode = lastDestinationTransaction.NextTransactionReferenceCode, // TRN-0001, TRN-0002 ...
                        CreatedBy = userId,
                        CreatedDateUtc = DateTime.UtcNow
                    };
                    await _unitOfWork.TableRepository<TbInventoryTransaction>().CreateAsync(destinationTransaction, userId);

                }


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
                _logger.Error(ex, ErpResources.Product);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Product), ex);
            }
        }

        public async Task<TransferWithItemsDto> GetTransferWithItemsAsync(Guid transferId, Guid organizationId)
        {
            // Validate input
            if (transferId == Guid.Empty) throw new ArgumentNullException(nameof(transferId));

            try
            {
                var transfer = await _unitOfWork.TableRepository<TbWarehouseTransfer>().FindAsync(a => a.Id == transferId && a.IsDeleted == false);
                var items = await _unitOfWork.TableRepository<TbWarehouseTransferItem>().GetAsync(a => a.TransferId == transferId && a.IsDeleted == false);

                var transferDto = _mapper.MapModel<TbWarehouseTransfer, WarehouseTransferDto>(transfer);
                var itemsDtos = _mapper.MapList<TbWarehouseTransferItem, WarehouseTransferItemDto>(items).ToList();

                return new TransferWithItemsDto
                {
                    WarehouseTransfer = transferDto,
                    Items = itemsDtos
                };
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.WarehouseTransfers);
                throw new Exception(string.Format(ValidationResources.RetrieveEntityError, ErpResources.WarehouseTransfers), ex);
            }
        }

    }
}
