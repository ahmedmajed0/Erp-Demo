using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Services.Base;
using Common.Enumerations.Attachment;
using Common.Enumerations.CommonEntities;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Enumerations.Purchase.PurchaseReturn;
using Common.StaticClasses;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Domains.Entities.Attachment;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseReturn
{

    public class PurchaseReturnService : BaseService<TbPurchaseReturn, PurchaseReturnDto>, IPurchaseReturnService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeService _dateTimeService;
        private readonly IInventoryService _inventoryService;
        private readonly IAttachmentService _attachmentService;
        private readonly IFileUploadService _fileUploadService;
        private readonly IVwPurchaseInvoiceService _vwPurchaseInvoiceService;

        public PurchaseReturnService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IDateTimeService dateTimeService,
            IInventoryService inventoryService,
            IAttachmentService attachmentService,
            IFileUploadService fileUploadService,
            IVwPurchaseInvoiceService vwPurchaseInvoiceService)
            : base(unitOfWork.TableRepository<TbPurchaseReturn>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _dateTimeService = dateTimeService;
            _inventoryService = inventoryService;
            _attachmentService = attachmentService;
            _fileUploadService = fileUploadService;
            _vwPurchaseInvoiceService = vwPurchaseInvoiceService;
        }

        public async Task<OperationResult> PurchaseReturnHandlerAsync(PurchaseReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction)
        {
            try
            {

                // Validate attachments using the service
                if (attachments != null && attachments.Count > 0)
                {
                    var validation = _fileUploadService.ValidateAttachments(
                        attachments,
                        FileUploadConfig.MaxFiles,
                        (int)FileUploadConfig.MaxFileSizeBytes
                    );

                    if (!validation.isValid)
                    {
                        return OperationResult.FailureResult(validation.errorMessage);
                    }
                }

                //remove the items with returned quantity = 0
                dto.Items.RemoveAll(x => x.ReturnedQuantity <= 0);

                if(dto.Items.Count == 0)
                    return OperationResult.FailureResult(ErpResources.PurchaseReturnInvoice_ReturnedQuantityRequired);



                // Validate items if approving
                if (submitAction == SaveActionType.Approve && (dto.Items?.Any() != true))
                {
                    return OperationResult.FailureResult(ErpResources.PurchaseReturnInvoice_CannotApproveWithoutItems);
                }

                // Determine and set status
                dto.Status = DetermineStatus(submitAction);


                OperationResult result = new OperationResult();

                if (dto.Id == Guid.Empty)
                    result = await CreateAsync(dto);

                else
                    result = await UpdateAsync(dto);

                if (!result.Success)
                    return result;

                // Return proper message
                string successMessage = submitAction == SaveActionType.Draft
                    ? NotifiAndAlertsResources.PurchaseReturn_SavedAsDraft
                    : NotifiAndAlertsResources.PurchaseReturn_Approved;

                return OperationResult.SuccessResult(successMessage);
            }
            catch (Exception ex)
            {
                // i am loohing in inner functions to handle transaction rollback
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var purchaseInvoice = await _unitOfWork.Repository<TbPurchaseInvoice>().FindAsyncNoTracking(x => x.Id == id && x.Type == PurchaseType.PurchaseInvoice);

                if (purchaseInvoice == null)
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_NotFound);

                if (purchaseInvoice.Status != PurchaseStatus.Draft)
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_OnlyDraftCanBeApproved);

                purchaseInvoice.Status = PurchaseStatus.Approved;
                await _unitOfWork.TableRepository<TbPurchaseInvoice>().UpdateAsync(purchaseInvoice);

                var items = await _unitOfWork.Repository<TbPurchaseInvoiceItem>().GetAsync(a => a.InvoiceId == id);
                var itemsDtos = _mapper.MapList<TbPurchaseInvoiceItem, PurchaseInvoiceItemDto>(items).ToList();

                var inventoryResult = await _inventoryService.AddPurchasedItemsToInventoryAsync(purchaseInvoice.WarehouseId, itemsDtos);
                if (!inventoryResult.Success)
                {
                    _unitOfWork.Rollback();
                    return inventoryResult;
                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(ErpResources.PurchaseInvoice_ApprovedSuccess);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error in ApproveAsync for Purchase Invoice");
                return OperationResult.FailureResult(ErpResources.PurchaseInvoice_ApprovedFailed);
            }
        }

        private new async Task<OperationResult> CreateAsync(PurchaseReturnDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var purchaseReturnEntity = _mapper.MapModel<PurchaseReturnDto, TbPurchaseReturn>(dto);
                purchaseReturnEntity.ReferenceCode = await GenerateNextReferenceCodeAsync();


                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var result = await _unitOfWork.TableRepository<TbPurchaseReturn>().CreateAsync(purchaseReturnEntity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                    {
                        item.PurchaseReturnId = result.Id;
                    }

                    var itemEntities = _mapper.MapList<PurchaseReturnItemDto, TbPurchaseReturnItem>(dto.Items);
                    await _unitOfWork.TableRepository<TbPurchaseReturnItem>().AddRangeAsync(itemEntities);

                    //if the action is approve increase the invetory quantitis
                    if (dto.Status == PurchaseReturnStatus.Approved)
                    {
                        var inventoryResult = await _inventoryService.DeductReturnedItemsToInventoryAsync(dto.WarehouseId, dto.Items);
                        if (!inventoryResult.Success)
                        {
                            _unitOfWork.Rollback();
                            return inventoryResult;
                        }
                    }

                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while creating Purchase Invoice", ex);
                throw;
            }
        }

        private new async Task<OperationResult> UpdateAsync(PurchaseReturnDto dto)
        {

            try
            {
                // first check if he try to update approved Pi
                var oldPurchaseReturn = await _unitOfWork.TableRepository<TbPurchaseReturn>().FindAsyncNoTracking(a => a.Id == dto.Id);

                if (oldPurchaseReturn == null)
                    throw new Exception(ValidationResources.UnexpectedError);

                if (oldPurchaseReturn.Status == PurchaseReturnStatus.Approved)
                    return OperationResult.FailureResult(ErpResources.PurchaseReturnInvoice_CannotEditApprovedPRI);

                await _unitOfWork.BeginTransactionAsync();


                var purchaseReturnEntity = _mapper.MapModel<PurchaseReturnDto, TbPurchaseReturn>(dto);

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var poResult = await _unitOfWork.TableRepository<TbPurchaseReturn>().UpdateAsync(purchaseReturnEntity);

                await SyncItems(poResult.Id, dto.Items);

                // Update inventory if approved
                if (dto.Status == PurchaseReturnStatus.Approved)
                {
                    var inventoryResult = await _inventoryService.DeductReturnedItemsToInventoryAsync(dto.WarehouseId, dto.Items);
                    if (!inventoryResult.Success)
                    {
                        _unitOfWork.Rollback();
                        return inventoryResult;
                    }
                }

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

        public async Task<PurchaseReturnDto> FindWithDetailsAsync(Guid id)
        {
            var dto = new PurchaseReturnDto();

            var purchaseReturn = await _unitOfWork.TableRepository<TbPurchaseReturn>().FindByIdAsync(id);

            if (purchaseReturn == null)
                throw new NotFoundException("Purchase invoice not found.", _logger);

            dto = _mapper.MapModel<TbPurchaseReturn, PurchaseReturnDto>(purchaseReturn);

            var items = await _unitOfWork.Repository<TbPurchaseReturnItem>()
                .GetAsync(a => a.PurchaseReturnId == id);
            dto.Items = _mapper.MapList<TbPurchaseReturnItem, PurchaseReturnItemDto>(items).ToList();

            return dto;
        }

        public async Task<PurchaseReturnFormDto> PrepareInvoiceForReturnAsync(Guid invoiceId)
        {
            try
            {
                var formDto = new PurchaseReturnFormDto();
                formDto.OriginalInvoiceDetails = await CheckAndUpdateReturnableItems(invoiceId);



                formDto.PurchaseReturn = new PurchaseReturnDto
                {
                    OriginalInvoiceId = formDto.OriginalInvoiceDetails.Invoice.PurchaseInvoiceId,
                    SupplierId = formDto.OriginalInvoiceDetails.Invoice.SupplierId,
                    WarehouseId = formDto.OriginalInvoiceDetails.Invoice.WarehouseId,
                    ReferenceCode = await GenerateNextReferenceCodeAsync(),
                    OrganizationId = formDto.OriginalInvoiceDetails.Invoice.OrganizationId,
                    SubTotal = formDto.OriginalInvoiceDetails.Invoice.SubTotal,
                    TotalTax = formDto.OriginalInvoiceDetails.Invoice.TotalTax,
                    TotalDiscount = formDto.OriginalInvoiceDetails.Invoice.TotalDiscount,
                    NetTotal = formDto.OriginalInvoiceDetails.Invoice.NetTotal,

                    Items = new List<PurchaseReturnItemDto>()
                };

                return formDto;
            }
            catch (Exception ex)
            {
                _logger.Error("Error while preparing purchase return form dto");
                throw new Exception();
            }

        }



        /// <summary>
        /// Helper Methods
        /// </summary>
        private async Task CalculateItemTotals(PurchaseReturnDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
            {
                dto.SubTotal = 0;
                dto.TotalTax = 0;
                dto.TotalDiscount = 0;
                dto.NetTotal = 0;
                return;
            }


            // Calculate totals
            decimal subTotal = 0;
            decimal totalTax = 0;
            decimal totalDiscount = 0;
            decimal netTotal = 0;

            foreach (var item in dto.Items)
            {

                var originalItem = await _unitOfWork.TableRepository<TbPurchaseInvoiceItem>().FindAsyncNoTracking(x => x.Id == item.OriginalInvoiceItemId);
                //Fill snapshots

                item.ProductName = originalItem.ProductName;
                item.ProductCode = originalItem.ProductCode ?? "-";
                item.UnitOfMeasure = originalItem.UnitOfMeasure;  
                item.TaxRate = originalItem.TaxRate;      
                item.TaxType = originalItem.TaxType;      

                // Calculate tax amount
                if (item.IsTaxIncluded)
                {
                    // If tax is included in the price
                    var gross = item.UnitPrice * item.ReturnedQuantity;
                    var taxRate = item.TaxRate / 100m;


                    item.SubTotal = Math.Round(gross / (1 + taxRate), 2);
                    item.TaxAmount = Math.Round(gross - item.SubTotal, 2);
                }
                else
                {
                    item.SubTotal = item.UnitPrice * item.ReturnedQuantity;
                    item.TaxAmount = item.SubTotal * (item.TaxRate / 100);
                }

                // Calculate discount amount
                decimal itemDiscountAmount = item.DiscountType == DiscountType.Percentage
                                            ? item.SubTotal * (item.DiscountRate / 100)
                                            : item.DiscountRate;

                // Update item values
                item.DiscountAmount = itemDiscountAmount;
                item.TotalPrice = item.SubTotal + item.TaxAmount - itemDiscountAmount;

                // Accumulate invoice totals
                subTotal += item.SubTotal;
                totalTax += item.TaxAmount;
                totalDiscount += itemDiscountAmount;
                netTotal += item.TotalPrice;
            }

            // Set invoice totals
            dto.SubTotal = subTotal;
            dto.TotalTax = totalTax;
            dto.TotalDiscount = totalDiscount;
            dto.NetTotal = netTotal;
            dto.AvailableBalance = netTotal;
        }
        private async Task SyncItems(Guid purchaseReturnId, List<PurchaseReturnItemDto> newItems)
        {
            try
            {
                var repo = _unitOfWork.TableRepository<TbPurchaseReturnItem>();

                // Get existing items
                var oldItems = (await repo.GetAsync(x => x.PurchaseReturnId == purchaseReturnId)).ToList();

                // Insert new items
                var newOnes = newItems.Where(x => x.Id == Guid.Empty).ToList();
                foreach (var item in newOnes)
                {
                    item.PurchaseReturnId = purchaseReturnId;
                    var entity = _mapper.MapModel<PurchaseReturnItemDto, TbPurchaseReturnItem>(item);
                    await repo.CreateAsync(entity);
                }

                // Update edited items
                var updatedOnes = newItems.Where(x => x.Id != Guid.Empty).ToList();
                foreach (var item in updatedOnes)
                {
                    var entity = _mapper.MapModel<PurchaseReturnItemDto, TbPurchaseReturnItem>(item);
                    await repo.UpdateAsync(entity);
                }

                // Delete removed items
                var deletedOnes = oldItems
                    .Where(x => !newItems.Any(n => n.Id == x.Id))
                    .ToList();

                foreach (var del in deletedOnes)
                    await repo.HardDeleteAsync(del.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while syncing Purchase Invoice items", ex);
                throw;
            }
        }

        private PurchaseReturnStatus DetermineStatus(SaveActionType submitAction)
        {
            return submitAction switch
            {
                SaveActionType.Draft => PurchaseReturnStatus.Draft,
                SaveActionType.Approve => PurchaseReturnStatus.Approved,
                _ => throw new ArgumentException("Invalid submit action.", nameof(submitAction))
            };
        }

        public async Task<string> GenerateNextReferenceCodeAsync()
        {
            var prefix = $"{ReferenceCodePrefixes.PurchaseReturn}{ReferenceCodePrefixes.Separator}";

            var existing = (await _unitOfWork.Repository<TbPurchaseReturn>()
                .GetAsync(a => a.ReferenceCode.StartsWith(prefix)))
                .OrderByDescending(t => t.CreatedDateUtc)
                .FirstOrDefault();

            int nextNumber = 1;
            if (existing != null && !string.IsNullOrWhiteSpace(existing.ReferenceCode))
            {
                var parts = existing.ReferenceCode.Split(ReferenceCodePrefixes.Separator);
                if (parts.Length >= 2 && int.TryParse(parts.Last(), out int parsed))
                {
                    nextNumber = parsed + 1;
                }
            }

            return $"{ReferenceCodePrefixes.PurchaseReturn}{ReferenceCodePrefixes.Separator}{nextNumber:D4}";
        }

        private async Task<PurchaseInvoiceDetailsDto> CheckAndUpdateReturnableItems(Guid invoiceId)
        {
            var originalInvoiceDetails = await _vwPurchaseInvoiceService.GetInvoiceDetailsAsync(invoiceId);
            // update the quantity returnable
            foreach (var item in originalInvoiceDetails.Items)
            {

                var oldReturnedItems = await _unitOfWork.Repository<TbPurchaseReturnItem>().GetAsync(x => x.OriginalInvoiceItemId == item.Id);


                if (oldReturnedItems != null && oldReturnedItems.Any())
                {
                    item.Quantity = item.Quantity - oldReturnedItems.Sum(x => x.ReturnedQuantity);

                    // Calculate tax amount
                    if (item.IsTaxIncluded)
                    {
                        // If tax is included in the price
                        var gross = item.UnitPrice * item.Quantity;
                        var taxRate = item.TaxRate / 100m;


                        item.SubTotal = Math.Round(gross / (1 + taxRate), 2);
                        item.TaxAmount = Math.Round(gross - item.SubTotal, 2);
                    }
                    else
                    {
                        item.SubTotal = item.UnitPrice * item.Quantity;
                        item.TaxAmount = item.SubTotal * (item.TaxRate / 100);
                    }

                    // Calculate discount amount
                    decimal itemDiscountAmount = item.DiscountType == DiscountType.Percentage
                                                ? item.SubTotal * (item.DiscountRate / 100)
                                                : item.DiscountRate;

                    // Update item values
                    item.DiscountAmount = itemDiscountAmount;
                    item.TotalPrice = item.SubTotal + item.TaxAmount - itemDiscountAmount;

                }

            }

            originalInvoiceDetails.Items.RemoveAll(x => x.Quantity <= 0);

            // update the totals
            originalInvoiceDetails.Invoice.SubTotal = originalInvoiceDetails.Items.Sum(x => x.SubTotal);
            originalInvoiceDetails.Invoice.TotalTax = originalInvoiceDetails.Items.Sum(x => x.TaxAmount);
            originalInvoiceDetails.Invoice.TotalDiscount = originalInvoiceDetails.Items.Sum(x => x.DiscountAmount);
            originalInvoiceDetails.Invoice.NetTotal = originalInvoiceDetails.Items.Sum(x => x.TotalPrice);

            return originalInvoiceDetails;
        }
    }
}
