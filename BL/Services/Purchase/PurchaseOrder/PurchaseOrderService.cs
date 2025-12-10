using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Inventory.InventoryCount;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Services.Base;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using DAL.ResultModels;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.Purchase.PurchaseInvoice;
using Resources;
using Serilog;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseOrder
{
    public class PurchaseOrderService : BaseService<TbPurchaseInvoice, PurchaseOrderDto>, IPurchaseOrderService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeService _dateTimeService;

        public PurchaseOrderService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IDateTimeService dateTimeService)
            : base(unitOfWork.TableRepository<TbPurchaseInvoice>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _dateTimeService = dateTimeService;
        }

        public async Task<OperationResult> PurchaseOrderHandlerAsync(PurchaseOrderDto dto, PurchaseOrderAction submitAction)
        {
            try
            {
                OperationResult result = new OperationResult();

                if (dto.Id == Guid.Empty)
                    result = await CreateAsync(dto, submitAction);

                else
                    result = await UpdateAsync(dto, submitAction);

                if (!result.Success)
                    return result;

                // Return proper message
                string msg = submitAction == PurchaseOrderAction.Draft
                    ? NotifiAndAlertsResources.PurchaseOrder_SavedAsDraft
                    : NotifiAndAlertsResources.PurchaseOrder_Approved;

                return result;
            }
            catch (Exception ex)
            {
                _logger.Error("Error while subimit InventoryCount", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        // Approve existing draft
        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                var purchaseOrder = await _unitOfWork.Repository<TbPurchaseInvoice>()
                    .FindAsyncNoTracking(x => x.Id == id && x.Type == PurchaseType.PurchaseOrder);

                if (purchaseOrder == null)
                    return OperationResult.FailureResult("Purchase order not found.");

                if (purchaseOrder.Status != PurchaseStatus.Draft)
                    return OperationResult.FailureResult("Only draft purchase orders can be approved.");

                purchaseOrder.Status = PurchaseStatus.Approved;
                await _unitOfWork.TableRepository<TbPurchaseInvoice>().UpdateAsync(purchaseOrder);

                return OperationResult.SuccessResult("Purchase order approved successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in ApproveAsync for PO");
                return OperationResult.FailureResult("An error occurred while approving the purchase order.");
            }
        }

        private async Task<OperationResult> CreateAsync(PurchaseOrderDto dto, PurchaseOrderAction submitAction)
        {
            try
            {
                if (submitAction == PurchaseOrderAction.Approve && (dto.Items?.Any() != true))
                    return OperationResult.FailureResult(NotifiAndAlertsResources.PurchaseOrder_CannotApproveWithoutItems);

                await _unitOfWork.BeginTransactionAsync();

                if (submitAction == PurchaseOrderAction.Draft)
                    dto.Status = PurchaseStatus.Draft;

                else if (submitAction == PurchaseOrderAction.Approve)
                    dto.Status = PurchaseStatus.Approved;

                else
                    throw new ArgumentException("Invalid submit action.");

                var poEntity = _mapper.MapModel<PurchaseOrderDto, TbPurchaseInvoice>(dto);
                poEntity.Type = PurchaseType.PurchaseOrder;
                poEntity.ReferenceCode = await GenerateNextReferenceCodeAsync();

                var poResult = await _unitOfWork.TableRepository<TbPurchaseInvoice>().CreateAsync(poEntity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                    {
                        item.InvoiceId = poResult.Id;
                    }

                    var itemEntities = _mapper.MapList<PurchaseOrderItemDto, TbPurchaseInvoiceItem>(dto.Items);
                    await _unitOfWork.TableRepository<TbPurchaseInvoiceItem>().AddRangeAsync(itemEntities);
                }
                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while creating Purchase Order", ex);
                throw;
            }
        }

        private async Task<OperationResult> UpdateAsync(PurchaseOrderDto dto, PurchaseOrderAction submitAction)
        {
            try
            {
                if (submitAction == PurchaseOrderAction.Approve && (dto.Items?.Any() != true))
                    return OperationResult.FailureResult(NotifiAndAlertsResources.PurchaseOrder_CannotApproveWithoutItems);

                await _unitOfWork.BeginTransactionAsync();
                var poEntity = _mapper.MapModel<PurchaseOrderDto, TbPurchaseInvoice>(dto);
                if (submitAction == PurchaseOrderAction.Draft)
                    poEntity.Status = PurchaseStatus.Draft;

                else if (submitAction == PurchaseOrderAction.Approve)
                    poEntity.Status = PurchaseStatus.Approved;

                else
                    throw new ArgumentException("Invalid submit action.");

                var poResult = await _unitOfWork.TableRepository<TbPurchaseInvoice>().UpdateAsync(poEntity);

                await SyncItems(poResult.Id, dto.Items);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while updating Purchase Order", ex);
                throw;
            }

        }

        private async Task SyncItems(Guid purchaseOrderId, List<PurchaseOrderItemDto> newItems)
        {
            try
            {
                var repo = _unitOfWork.TableRepository<TbPurchaseInvoiceItem>();

                // Get existing items
                var oldItems = (await repo.GetAsync(x => x.InvoiceId == purchaseOrderId)).ToList();

                // Insert new items
                var newOnes = newItems.Where(x => x.Id == Guid.Empty).ToList();
                foreach (var item in newOnes)
                {
                    item.InvoiceId = purchaseOrderId;
                    var entity = _mapper.MapModel<PurchaseOrderItemDto, TbPurchaseInvoiceItem>(item);
                    await repo.CreateAsync(entity);
                }

                // Update edited items
                var updatedOnes = newItems.Where(x => x.Id != Guid.Empty).ToList();
                foreach (var item in updatedOnes)
                {
                    var entity = _mapper.MapModel<PurchaseOrderItemDto, TbPurchaseInvoiceItem>(item);
                    await repo.UpdateAsync(entity);
                }

                // Delete removed items
                var deletedOnes = oldItems
                    .Where(x => !newItems.Any(n => n.Id == x.Id))
                    .ToList();

                foreach (var del in deletedOnes)
                    await repo.DeleteAsync(del.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while syncing Purchase Order items", ex);
                throw;
            }
        }

        public async Task<PurchaseOrderDto> FindWithDetailsAsync(Guid id)
        {
            var dto = new PurchaseOrderDto();

            var purchaseOrder = await _unitOfWork.Repository<TbPurchaseInvoice>()
                .FindAsync(a => a.Id == id && a.Type == PurchaseType.PurchaseOrder);

            if (purchaseOrder == null)
                throw new NotFoundException("Purchase order not found.", _logger);

            dto = _mapper.MapModel<TbPurchaseInvoice, PurchaseOrderDto>(purchaseOrder);

            var items = await _unitOfWork.Repository<TbPurchaseInvoiceItem>()
                .GetAsync(a => a.InvoiceId == id);
            dto.Items = _mapper.MapList<TbPurchaseInvoiceItem, PurchaseOrderItemDto>(items).ToList();

            return dto;
        }

        private async Task<string> GenerateNextReferenceCodeAsync()
        {
            var prefix = "PO-";

            var existing = (await _unitOfWork.Repository<TbPurchaseInvoice>()
                .GetAsync(a => a.Type == PurchaseType.PurchaseOrder
                            && a.ReferenceCode.StartsWith(prefix)))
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

            return $"PO-{nextNumber:D4}";
        }
    }
}
