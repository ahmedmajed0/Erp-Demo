using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Services.Base;
using BL.Services.Inventory;
using Common.Enumerations.Attachment;
using Common.Enumerations.CommonEntities;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.StaticClasses;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Attachment;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Domains.Views.Purchase.PurchaseInvoice;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseInvoice
{
    public class PurchaseInvoiceService : BaseService<TbPurchaseInvoice, PurchaseInvoiceDto>, IPurchaseInvoiceService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeService _dateTimeService;
        private readonly IInventoryService _inventoryService;
        private readonly IAttachmentService _attachmentService;
        private readonly IFileUploadService _fileUploadService;

        public PurchaseInvoiceService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IDateTimeService dateTimeService,
            IInventoryService inventoryService,
            IAttachmentService attachmentService,
            IFileUploadService fileUploadService)
            : base(unitOfWork.TableRepository<TbPurchaseInvoice>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _dateTimeService = dateTimeService;
            _inventoryService = inventoryService;
            _attachmentService = attachmentService;
            _fileUploadService = fileUploadService;
        }

        public async Task<OperationResult> PurchaseInvoiceHandlerAsync(PurchaseInvoiceDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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

                // Validate items if approving
                if (submitAction == SaveActionType.Approve && (dto.Items?.Any() != true))
                {
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_CannotApproveWithoutItems);
                }

                // Determine and set status
                dto.Status = DetermineStatus(submitAction);


                OperationResult result = new OperationResult();

                if (dto.Id == Guid.Empty)
                    result = await CreateAsync(dto, attachments);

                else
                    result = await UpdateAsync(dto, attachments);

                if (!result.Success)
                    return result;

                // Return proper message
                string successMessage = submitAction == SaveActionType.Draft
                    ? NotifiAndAlertsResources.PurchaseInvoice_SavedAsDraft
                    : NotifiAndAlertsResources.PurchaseInvoice_Approved;

                return OperationResult.SuccessResult(successMessage);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while subimit InventoryCount", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public async Task<IEnumerable<PurchaseInvoiceDto>> GetUnPaidInvoicesBySupplierIdAsync(Guid supplierId)
        {
            try
            {
                var entities = await _unitOfWork.TableRepository<TbPurchaseInvoice>().GetAsync(a => a.SupplierId == supplierId && a.Type == PurchaseType.PurchaseInvoice
                && a.PaymentStatus != PaymentStatus.FullyPaid
                && (a.Status != PurchaseStatus.Draft || a.Status != PurchaseStatus.Cancelled));

                return _mapper.MapList<TbPurchaseInvoice, PurchaseInvoiceDto>(entities);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while get supplier invoices by supplier id");
                throw;
            }
        }
        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var purchaseInvoice= await _unitOfWork.Repository<TbPurchaseInvoice>().FindAsyncNoTracking(x => x.Id == id && x.Type == PurchaseType.PurchaseInvoice);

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

        private async Task<OperationResult> CreateAsync(PurchaseInvoiceDto dto, List<IFormFile> attachments)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var purchaseInvoiceEntity = _mapper.MapModel<PurchaseInvoiceDto, TbPurchaseInvoice>(dto);
                purchaseInvoiceEntity.Type = PurchaseType.PurchaseInvoice;
                purchaseInvoiceEntity.ReferenceCode = await GenerateNextReferenceCodeAsync();

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var result = await _unitOfWork.TableRepository<TbPurchaseInvoice>().CreateAsync(purchaseInvoiceEntity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                    {
                        item.PurchaseInvoiceId = result.Id;
                    }

                    var itemEntities = _mapper.MapList<PurchaseInvoiceItemDto, TbPurchaseInvoiceItem>(dto.Items);
                    await _unitOfWork.TableRepository<TbPurchaseInvoiceItem>().AddRangeAsync(itemEntities);

                    //if the action is approve increase the invetory quantitis
                    if (dto.Status == PurchaseStatus.Approved)
                    {
                        var inventoryResult = await _inventoryService.AddPurchasedItemsToInventoryAsync(dto.WarehouseId, dto.Items);
                        if (!inventoryResult.Success)
                        {
                            _unitOfWork.Rollback();
                            return inventoryResult;
                        }
                    }

                }

                // prepare the dto for upload attachments
                var uploadAttachmentDto = new UploadAttachmentsDto
                {
                    ReferenceId = result.Id,
                    ReferenceType = AttachmentReferenceType.PurchaseInvoice,
                    ExistingAttachments = dto.Attachments,
                    NewAttachments = attachments,
                    UploadPath = UploadFolders.PurchaseInvoices.Attachments
                };

                var attachmentResult = await _attachmentService.UploadAttachmentsAsync(uploadAttachmentDto);

                if (!attachmentResult.Success)
                {
                    _unitOfWork.Rollback();
                    return attachmentResult;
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

        private async Task<OperationResult> UpdateAsync(PurchaseInvoiceDto dto, List<IFormFile> attachments)
        {

            try
            {
                // first check if he try to update approved Pi
                var oldPurchaseInvoice = await _unitOfWork.TableRepository<TbPurchaseInvoice>().FindAsyncNoTracking(a => a.Id == dto.Id);

                if (oldPurchaseInvoice == null)
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_NotFound);

                if (oldPurchaseInvoice.Status == PurchaseStatus.Approved)
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_CannotEditApprovedPI);

                await _unitOfWork.BeginTransactionAsync();


                var purchaseInvoiceEntity = _mapper.MapModel<PurchaseInvoiceDto, TbPurchaseInvoice>(dto);
                purchaseInvoiceEntity.Type = PurchaseType.PurchaseInvoice; // ensure type is set correctly

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var poResult = await _unitOfWork.TableRepository<TbPurchaseInvoice>().UpdateAsync(purchaseInvoiceEntity);

                await SyncItems(poResult.Id, dto.Items);

                // Update inventory if approved
                if (dto.Status == PurchaseStatus.Approved)
                {
                    var inventoryResult = await _inventoryService.AddPurchasedItemsToInventoryAsync(dto.WarehouseId, dto.Items);
                    if (!inventoryResult.Success)
                    {
                        _unitOfWork.Rollback();
                        return inventoryResult;
                    }
                }


                // prepare the dto for upload attachments
                var uploadAttachmentDto = new UploadAttachmentsDto
                {
                    ReferenceId = poResult.Id,
                    ReferenceType = AttachmentReferenceType.PurchaseInvoice,
                    ExistingAttachments = dto.Attachments,
                    NewAttachments = attachments,
                    UploadPath = UploadFolders.PurchaseInvoices.Attachments
                };


                var attachmentResult = await _attachmentService.UploadAttachmentsAsync(uploadAttachmentDto);

                if (!attachmentResult.Success)
                {
                    _unitOfWork.Rollback();
                    return attachmentResult;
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

        public async Task<PurchaseInvoiceDto> FindWithDetailsAsync(Guid id)
        {
            var dto = new PurchaseInvoiceDto();

            var purchaseInvoice = await _unitOfWork.Repository<TbPurchaseInvoice>()
                .FindAsync(a => a.Id == id && a.Type == PurchaseType.PurchaseInvoice);

            if (purchaseInvoice == null)
                throw new NotFoundException("Purchase invoice not found.", _logger);

            dto = _mapper.MapModel<TbPurchaseInvoice, PurchaseInvoiceDto>(purchaseInvoice);

            var items = await _unitOfWork.Repository<TbPurchaseInvoiceItem>()
                .GetAsync(a => a.InvoiceId == id);
            dto.Items = _mapper.MapList<TbPurchaseInvoiceItem, PurchaseInvoiceItemDto>(items).ToList();

            var attachments = await _unitOfWork.Repository<TbAttachment>()
                .GetAsync(a => a.ReferenceId == id);

            dto.Attachments = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();

            return dto;
        }



        /// <summary>
        /// Helper Methods
        /// </summary>
        private async Task CalculateItemTotals(PurchaseInvoiceDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
            {
                dto.SubTotal = 0;
                dto.TotalTax = 0;
                dto.TotalDiscount = 0;
                dto.NetTotal = 0;
                return;
            }

            // Load taxes
            var taxIds = dto.Items.Where(i => i.TaxId.HasValue && i.TaxId.Value != Guid.Empty)
                                  .Select(i => i.TaxId.Value)
                                  .Distinct()
                                  .ToList();

            var taxes = new Dictionary<Guid, TbTax>();  //  Store full tax object
            if (taxIds.Any())
            {
                var taxEntities = await _unitOfWork.TableRepository<TbTax>()
                                                   .GetAsync(t => taxIds.Contains(t.Id));
                taxes = taxEntities.ToDictionary(t => t.Id, t => t);
            }

            // Load units
            var unitIds = dto.Items.Where(i => i.UnitId != Guid.Empty)
                                   .Select(i => i.UnitId)
                                   .Distinct()
                                   .ToList();

            var units = new Dictionary<Guid, TbUnit>();
            if (unitIds.Any())
            {
                var unitEntities = await _unitOfWork.TableRepository<TbUnit>()
                                                    .GetAsync(u => unitIds.Contains(u.Id));
                units = unitEntities.ToDictionary(u => u.Id, u => u);
            }



            // Load products
            var productIds = dto.Items.Where(i => i.ProductId != Guid.Empty)
                                   .Select(i => i.ProductId)
                                   .Distinct()
                                   .ToList();

            var products = new Dictionary<Guid, TbProduct>();
            if (productIds.Any())
            {
                var productEntities = await _unitOfWork.TableRepository<TbProduct>()
                                                    .GetAsync(p => productIds.Contains(p.Id));
                products = productEntities.ToDictionary(p => p.Id, p => p);
            }


            // Calculate totals
            decimal subTotal = 0;
            decimal totalTax = 0;
            decimal totalDiscount = 0;
            decimal netTotal = 0;

            foreach (var item in dto.Items)
            {
                //Fill snapshot of product name and code 
                if (products.TryGetValue(item.ProductId, out var product))
                {
                    item.ProductName = product.Title;
                    item.ProductCode = product.BarCode ?? "-";
                }


                //Fill snapshot of unit name
                if (units.TryGetValue(item.UnitId, out var unit))
                {
                    item.UnitOfMeasure = unit.TitleAr;  // Snapshot
                }


                if (item.TaxId.HasValue && item.TaxId.Value != Guid.Empty && taxes.TryGetValue(item.TaxId.Value, out var tax))
                {
                    item.TaxRate = tax.Rate;      // Snapshot at time of invoice
                    item.TaxType = tax.Type;      // Snapshot at time of invoice


                    // Calculate tax amount
                    if (item.IsTaxIncluded)
                    {
                        // If tax is included in the price
                        var gross = item.UnitPrice * item.Quantity;
                        var taxRate = tax.Rate / 100m;


                        item.SubTotal = Math.Round(gross / (1 + taxRate), 2);
                        item.TaxAmount = Math.Round(gross - item.SubTotal, 2);
                    }
                    else
                    {
                        item.SubTotal = item.UnitPrice * item.Quantity;
                        item.TaxAmount = item.SubTotal * (tax.Rate / 100);
                    }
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
            dto.RemainingAmountToPay = netTotal;
        }
        private async Task SyncItems(Guid purchaseInvoiceId, List<PurchaseInvoiceItemDto> newItems)
        {
            try
            {
                var repo = _unitOfWork.TableRepository<TbPurchaseInvoiceItem>();

                // Get existing items
                var oldItems = (await repo.GetAsync(x => x.InvoiceId == purchaseInvoiceId)).ToList();

                // Insert new items
                var newOnes = newItems.Where(x => x.Id == Guid.Empty).ToList();
                foreach (var item in newOnes)
                {
                    item.PurchaseInvoiceId = purchaseInvoiceId;
                    var entity = _mapper.MapModel<PurchaseInvoiceItemDto, TbPurchaseInvoiceItem>(item);
                    await repo.CreateAsync(entity);
                }

                // Update edited items
                var updatedOnes = newItems.Where(x => x.Id != Guid.Empty).ToList();
                foreach (var item in updatedOnes)
                {
                    var entity = _mapper.MapModel<PurchaseInvoiceItemDto, TbPurchaseInvoiceItem>(item);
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

        private PurchaseStatus DetermineStatus(SaveActionType submitAction)
        {
            return submitAction switch
            {
                SaveActionType.Draft => PurchaseStatus.Draft,
                SaveActionType.Approve => PurchaseStatus.Approved,
                _ => throw new ArgumentException("Invalid submit action.", nameof(submitAction))
            };
        }

        public async Task<string> GenerateNextReferenceCodeAsync()
        {
            var prefix = $"{ReferenceCodePrefixes.PurchaseInvoice}{ReferenceCodePrefixes.Separator}";

            var existing = (await _unitOfWork.Repository<TbPurchaseInvoice>()
                .GetAsync(a => a.Type == PurchaseType.PurchaseInvoice
                            && a.ReferenceCode.StartsWith(prefix)))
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

            return $"{ReferenceCodePrefixes.PurchaseInvoice}{ReferenceCodePrefixes.Separator}{nextNumber:D4}";
        }
    }
}
