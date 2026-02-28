using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Services.Base;
using Common.Enumerations.Attachment;
using Common.Enumerations.CommonEntities;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.StaticClasses;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Attachment;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Purchase.PurchaseOrder
{
    public class PurchaseOrderService : BaseService<TbPurchaseOrder, PurchaseOrderDto>, IPurchaseOrderService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeService _dateTimeService;
        private readonly IAttachmentService _attachmentService;
        private readonly IPurchaseInvoiceService _purchaseInvoiceService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ITimeZoneService _timeZoneService; //
        private readonly IRequestContextService _requestContext; // 

        public PurchaseOrderService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IDateTimeService dateTimeService,
            IAttachmentService attachmentService,
            IPurchaseInvoiceService purchaseInvoiceService,
            IFileUploadService fileUploadService,
            ITimeZoneService timeZoneService,
            IRequestContextService requestContext)
            : base(unitOfWork.TableRepository<TbPurchaseOrder>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _dateTimeService = dateTimeService;
            _attachmentService = attachmentService;
            _fileUploadService = fileUploadService;
            _purchaseInvoiceService = purchaseInvoiceService;
            _timeZoneService = timeZoneService;
            _requestContext = requestContext;
        }

        public async Task<OperationResult> PurchaseOrderHandlerAsync(PurchaseOrderDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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
                    return OperationResult.FailureResult(NotifiAndAlertsResources.PurchaseOrder_CannotApproveWithoutItems);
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
                string msg = submitAction == SaveActionType.Draft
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

        public async Task<PurchaseOrderDto> FindWithDetailsAsync(Guid id)
        {
            var dto = new PurchaseOrderDto();

            var purchaseOrder = await _unitOfWork.Repository<TbPurchaseOrder>().FindAsync(a => a.Id == id);

            if (purchaseOrder == null)
                throw new NotFoundException("Purchase order not found.", _logger);

            dto = _mapper.MapModel<TbPurchaseOrder, PurchaseOrderDto>(purchaseOrder);

            var items = await _unitOfWork.Repository<TbPurchaseOrderItem>().GetAsync(a => a.OrderId == id);
            dto.Items = _mapper.MapList<TbPurchaseOrderItem, PurchaseOrderItemDto>(items).ToList();

            var attachments = await _unitOfWork.Repository<TbAttachment>()
                .GetAsync(a => a.ReferenceId == id);

            dto.Attachments = _mapper.MapList<TbAttachment, Shared.DTOs.Attachment.AttachmentDto>(attachments).ToList();

            return dto;
        }
        // Approve existing draft

        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var purchaseOrder = await _unitOfWork.Repository<TbPurchaseOrder>().FindAsyncNoTracking(x => x.Id == id);

                if (purchaseOrder == null)
                    return OperationResult.FailureResult(ErpResources.PurchaseOrder_NotFound);

                if (purchaseOrder.Status != DocumentStatus.Draft)
                    return OperationResult.FailureResult(ErpResources.PurchaseOrder_OnlyDraftCanBeApproved);

                purchaseOrder.Status = DocumentStatus.Approved;
                await _unitOfWork.TableRepository<TbPurchaseOrder>().UpdateAsync(purchaseOrder);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(ErpResources.PurchaseOrder_ApprovedSuccess);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error in ApproveAsync for PO");
                return OperationResult.FailureResult(ErpResources.PurchaseOrder_ApprovedFailed);
            }
        }
        public async Task<OperationResult> CreatePurchaseInvoiceFromOrderAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var purchaseOrder = await _unitOfWork.Repository<TbPurchaseOrder>().FindAsyncNoTracking(x => x.Id == id);

                if (purchaseOrder == null)
                    return OperationResult.FailureResult(ErpResources.PurchaseOrder_NotFound);

                if (purchaseOrder.Status == DocumentStatus.Invoiced)
                    return OperationResult.FailureResult(ErpResources.PurchaseOrder_CannotApproveInvoiced);

                purchaseOrder.Status = DocumentStatus.Invoiced;
                await _unitOfWork.TableRepository<TbPurchaseOrder>().UpdateAsync(purchaseOrder);

                // now create copy of PO to Purchase Invoice
                TbPurchaseInvoice purchaseInvoice = _mapper.MapModel<TbPurchaseOrder, TbPurchaseInvoice>(purchaseOrder);

                purchaseInvoice.Id = Guid.Empty;
                purchaseInvoice.Status = DocumentStatus.Draft;
                purchaseInvoice.SupplyDateUtc = DateTime.UtcNow;
                purchaseInvoice.ReferenceCode = await _purchaseInvoiceService.GenerateNextReferenceCodeAsync();
                purchaseInvoice.RemainingAmountToPay = purchaseOrder.NetTotal;
                purchaseInvoice.ConvertedFromPOId = purchaseOrder.Id;

                var result = await _unitOfWork.TableRepository<TbPurchaseInvoice>().CreateAsync(purchaseInvoice);

                //Copy PO Items to PurchaseInvoice

                var purchaseOrderItems = (await _unitOfWork.TableRepository<TbPurchaseOrderItem>().GetAsync(a => a.OrderId == id && a.IsDeleted == false)).ToList();

                //map to invoice items
                List<TbPurchaseInvoiceItem> purchaseInvoiceItems = _mapper.MapList<TbPurchaseOrderItem, TbPurchaseInvoiceItem>(purchaseOrderItems).ToList();

                foreach (var item in purchaseInvoiceItems)
                {
                    item.Id = Guid.Empty;
                    item.InvoiceId = result.Id;
                }

                await _unitOfWork.TableRepository<TbPurchaseInvoiceItem>().AddRangeAsync(purchaseInvoiceItems);

                //Copy PO Attachments to PurchaseInvoice
                var purchaseOrderAttachments = (await _unitOfWork.TableRepository<TbAttachment>().GetAsync(a => a.ReferenceId == id && a.IsDeleted == false)).ToList();
                List<TbAttachment> purchaseInvoiceAttachments = purchaseOrderAttachments;

                foreach (var item in purchaseInvoiceAttachments)
                {
                    item.Id = Guid.Empty;
                    item.ReferenceId = result.Id;
                    item.ReferenceType = AttachmentReferenceType.PurchaseInvoice;
                }

                await _unitOfWork.TableRepository<TbAttachment>().AddRangeAsync(purchaseInvoiceAttachments);


                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(ErpResources.PurchaseOrder_BillingSuccess);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error in ApproveAsync for PO");
                return OperationResult.FailureResult(ErpResources.PurchaseOrder_BillingFailed);
            }
        }

        private async Task<OperationResult> CreateAsync(PurchaseOrderDto dto, List<IFormFile> attachments)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var poEntity = _mapper.MapModel<PurchaseOrderDto, TbPurchaseOrder>(dto);

                // Transform Local → UTC 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                poEntity.IssueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.IssueDate, orgTimeZone);
                poEntity.DueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.DueDate, orgTimeZone);

                poEntity.ReferenceCode = await GenerateNextReferenceCodeAsync();

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var poResult = await _unitOfWork.TableRepository<TbPurchaseOrder>().CreateAsync(poEntity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                    {
                        item.OrderId = poResult.Id;
                    }

                    var itemEntities = _mapper.MapList<PurchaseOrderItemDto, TbPurchaseOrderItem>(dto.Items);
                    await _unitOfWork.TableRepository<TbPurchaseOrderItem>().AddRangeAsync(itemEntities);
                }

                // prepare the dto for upload attachments
                var uploadAttachmentDto = new UploadAttachmentsDto
                {
                    ReferenceId = poResult.Id,
                    ReferenceType = AttachmentReferenceType.PurchaseOrder,
                    ExistingAttachments = dto.Attachments,
                    NewAttachments = attachments,
                    UploadPath = UploadFolders.PurchaseOrders.Attachments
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
                _logger.Error("Error while creating Purchase Order", ex);
                throw;
            }
        }

        private async Task<OperationResult> UpdateAsync(PurchaseOrderDto dto, List<IFormFile> attachments)
        {

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // first check if he try to update approved PO
                var oldPO = await _unitOfWork.TableRepository<TbPurchaseOrder>().FindAsyncNoTracking(a => a.Id == dto.Id);

                if (oldPO.Status == DocumentStatus.Approved)
                    return OperationResult.FailureResult(NotifiAndAlertsResources.PurchaseOrder_CannotEditApprovedPO);

                var poEntity = _mapper.MapModel<PurchaseOrderDto, TbPurchaseOrder>(dto);

                // Transform Local → UTC 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                poEntity.IssueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.IssueDate, orgTimeZone);
                poEntity.DueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.DueDate, orgTimeZone);

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var poResult = await _unitOfWork.TableRepository<TbPurchaseOrder>().UpdateAsync(poEntity);

                await SyncItems(poResult.Id, dto.Items);


                // prepare the dto for upload attachments
                var uploadAttachmentDto = new UploadAttachmentsDto
                {
                    ReferenceId = poResult.Id,
                    ReferenceType = AttachmentReferenceType.PurchaseOrder,
                    ExistingAttachments = dto.Attachments,
                    NewAttachments = attachments,
                    UploadPath = UploadFolders.PurchaseOrders.Attachments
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

        private async Task SyncItems(Guid purchaseOrderId, List<PurchaseOrderItemDto> newItems)
        {
            try
            {
                var repo = _unitOfWork.TableRepository<TbPurchaseOrderItem>();

                // Get existing items
                var oldItems = (await repo.GetAsync(x => x.OrderId == purchaseOrderId)).ToList();

                // Insert new items
                var newOnes = newItems.Where(x => x.Id == Guid.Empty).ToList();
                foreach (var item in newOnes)
                {
                    item.OrderId = purchaseOrderId;
                    var entity = _mapper.MapModel<PurchaseOrderItemDto, TbPurchaseOrderItem>(item);
                    await repo.CreateAsync(entity);
                }

                // Update edited items
                var updatedOnes = newItems.Where(x => x.Id != Guid.Empty).ToList();
                foreach (var item in updatedOnes)
                {
                    var entity = _mapper.MapModel<PurchaseOrderItemDto, TbPurchaseOrderItem>(item);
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
                _logger.Error("Error while syncing Purchase Order items", ex);
                throw;
            }
        }

        /// <summary>
        /// Calculates item-level and invoice-level totals (SubTotal, Tax, Discount, NetTotal)
        /// </summary>
        private async Task CalculateItemTotals(PurchaseOrderDto dto)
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

        }

        private DocumentStatus DetermineStatus(SaveActionType submitAction)
        {
            return submitAction switch
            {
                SaveActionType.Draft => DocumentStatus.Draft,
                SaveActionType.Approve => DocumentStatus.Approved,
                _ => throw new ArgumentException("Invalid submit action.", nameof(submitAction))
            };
        }
        public async Task<string> GenerateNextReferenceCodeAsync()
        {
            var prefix = $"{ReferenceCodePrefixes.PurchaseOrder}{ReferenceCodePrefixes.Separator}";

            var existing = (await _unitOfWork.Repository<TbPurchaseOrder>()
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

            return $"{ReferenceCodePrefixes.PurchaseOrder}{ReferenceCodePrefixes.Separator}{nextNumber:D4}";
        }
    }
}
