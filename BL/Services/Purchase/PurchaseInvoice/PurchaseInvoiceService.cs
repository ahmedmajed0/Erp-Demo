using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Contracts.Services.SupplierPaymentVoucher;
using BL.Extensions;
using BL.Services.Base;
using Common.Enumerations.Attachment;
using Common.Enumerations.CommonEntities;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Enumerations.ReferenceCodeCounter;
using Common.StaticClasses;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using Domains.Entities.Attachment;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Supplier;
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Domains.Views.Purchase.PurchaseInvoice;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.Search;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;
using System.Linq.Expressions;

namespace BL.Services.Purchase.PurchaseInvoice
{
    public class PurchaseInvoiceService : BaseService<TbPurchaseInvoice, PurchaseInvoiceDto>, IPurchaseInvoiceService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITimeZoneService _timeZoneService; 
        private readonly IInventoryService _inventoryService;
        private readonly IAttachmentService _attachmentService;
        private readonly IFileUploadService _fileUploadService;
        private readonly IRequestContextService _requestContext; 
        private readonly IPurchaseJournalService _purchaseJournalService;
        private readonly IVwSupplierPaymentDetailService _paymentService;
        private readonly IPurchaseReturnUsageService _returnUsageService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public PurchaseInvoiceService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            ITimeZoneService timeZoneService,
            IInventoryService inventoryService,
            IAttachmentService attachmentService,
            IFileUploadService fileUploadService,
            IRequestContextService requestContext,
            IPurchaseJournalService purchaseJournalService,
            IVwSupplierPaymentDetailService paymentService,
            IPurchaseReturnUsageService returnUsageService,
            IReferenceCodeSequenceService referenceCodeSequenceService)
            : base(unitOfWork.TableRepository<TbPurchaseInvoice>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _requestContext = requestContext;
            _paymentService = paymentService;
            _timeZoneService = timeZoneService;
            _inventoryService = inventoryService;
            _attachmentService = attachmentService;
            _fileUploadService = fileUploadService;
            _returnUsageService = returnUsageService;
            _purchaseJournalService = purchaseJournalService;
            _referenceCodeSequenceService = referenceCodeSequenceService;
        }

        public async Task<PaginatedDataModel<PurchaseInvoiceDto>> GetPageAsync(PurchaseInvoiceSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);


            // Get Organization TimeZone 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

            var searchModel = criteriaModel as PurchaseInvoiceSearchDto;

            Expression<Func<TbPurchaseInvoice, bool>> filter = x => x.IsDeleted == false;

            if (searchModel != null)
            {
                if (searchModel.SupplierId.HasValue)
                {
                    filter = filter.And(x => x.SupplierId == searchModel.SupplierId.Value);
                }

                if (searchModel.WarehouseId.HasValue)
                {
                    filter = filter.And(x => x.WarehouseId == searchModel.WarehouseId.Value);
                }

                if (searchModel.Status.HasValue)
                {
                    filter = filter.And(x => x.Status == searchModel.Status.Value);
                }

                if (searchModel.PaymentStatus.HasValue)
                {
                    filter = filter.And(x => x.PaymentStatus == searchModel.PaymentStatus.Value);
                }

                if (!string.IsNullOrWhiteSpace(searchModel.ReferenceCode))
                {
                    var refTerm = searchModel.ReferenceCode.Trim().ToLower();
                    filter = filter.And(x => x.ReferenceCode != null && x.ReferenceCode.ToLower().Contains(refTerm));
                }


                if (searchModel.StartDate.HasValue)
                {
                    var startUtc = TimeZoneInfo.ConvertTimeToUtc(searchModel.StartDate.Value.Date, orgTimeZone);
                    filter = filter.And(x => x.IssueDateUtc >= startUtc);
                }

                if (searchModel.EndDate.HasValue)
                {
                    var endUtc = TimeZoneInfo.ConvertTimeToUtc(searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1), orgTimeZone);
                    filter = filter.And(x => x.IssueDateUtc <= endUtc);
                }
            }

            var result = await _unitOfWork.TableRepository<TbPurchaseInvoice>().GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.IssueDateUtc).ThenByDescending(x => x.ReferenceCode));

            var dtos = _mapper.MapList<TbPurchaseInvoice, PurchaseInvoiceDto>(result.Items);

            //  Transform UTC → Local 
            foreach (var dto in dtos)
            {
                dto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.IssueDate, orgTimeZone);
                dto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, orgTimeZone);
                dto.SupplyDate = TimeZoneInfo.ConvertTimeFromUtc(dto.SupplyDate, orgTimeZone);
            }

            return new PaginatedDataModel<PurchaseInvoiceDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }

        public async Task<OperationResult> SaveAsync(PurchaseInvoiceDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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


                OperationResult result = new OperationResult();

                await _unitOfWork.BeginTransactionAsync();

                if (dto.Id == Guid.Empty)
                    result = await CreateAsync(dto, attachments);

                else
                    result = await UpdateAsync(dto, attachments);

                if (!result.Success)
                {
                    _unitOfWork.Rollback();
                    return result;
                }

                if (submitAction == SaveActionType.Approve)
                {
                    var approveResult = await ApproveAsync(result.Id);

                    if (!approveResult.Success)
                    {
                        _unitOfWork.Rollback();
                        return approveResult;
                    }
                }

                await _unitOfWork.CommitAsync();

                // Return proper message
                string successMessage = submitAction == SaveActionType.Draft
                    ? NotifiAndAlertsResources.PurchaseInvoice_SavedAsDraft
                    : NotifiAndAlertsResources.PurchaseInvoice_Approved;

                return OperationResult.SuccessResult(successMessage);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while subimit InventoryCount", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public new async Task<PurchaseInvoiceDto> FindByIdAsync(Guid id)
        {
            var dto = new PurchaseInvoiceDto();

            var purchaseInvoice = await _unitOfWork.TableRepository<TbPurchaseInvoice>().FindAsync(a => a.Id == id);

            if (purchaseInvoice == null)
                throw new NotFoundException("Purchase invoice not found.", _logger);

            dto = _mapper.MapModel<TbPurchaseInvoice, PurchaseInvoiceDto>(purchaseInvoice);

            //  Transform UTC → Local 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
            dto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.IssueDate, orgTimeZone);
            dto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, orgTimeZone);
            dto.SupplyDate = TimeZoneInfo.ConvertTimeFromUtc(dto.SupplyDate, orgTimeZone);

            var items = await _unitOfWork.TableRepository<TbPurchaseInvoiceItem>().GetAsync(a => a.PurchaseInvoiceId == id);
            dto.Items = _mapper.MapList<TbPurchaseInvoiceItem, PurchaseInvoiceItemDto>(items).ToList();

            var attachments = await _unitOfWork.TableRepository<TbAttachment>().GetAsync(a => a.ReferenceId == id);

            dto.Attachments = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();

            return dto;
        }
        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var purchaseInvoice = await _unitOfWork.TableRepository<TbPurchaseInvoice>().FindAsync(x => x.Id == id);

                if (purchaseInvoice == null)
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_NotFound);

                if (purchaseInvoice.Status != DocumentStatus.Draft)
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_OnlyDraftCanBeApproved);

                purchaseInvoice.Status = DocumentStatus.Approved;
                await _unitOfWork.TableRepository<TbPurchaseInvoice>().UpdateAsync(purchaseInvoice);

                var items = await _unitOfWork.TableRepository<TbPurchaseInvoiceItem>().GetAsync(a => a.PurchaseInvoiceId == id);
                var itemsDtos = _mapper.MapList<TbPurchaseInvoiceItem, PurchaseInvoiceItemDto>(items).ToList();

                var inventoryResult = await _inventoryService.AddPurchasedItemsToInventoryAsync(purchaseInvoice.WarehouseId, itemsDtos);
                if (!inventoryResult.Success)
                    return OperationResult.FailureResult(inventoryResult.Message);

                var journalResult = await _purchaseJournalService.CreatePurchaseInvoiceEntryAsync(id);

                if (!journalResult.Success)
                {
                    _unitOfWork.Rollback();
                    return OperationResult.FailureResult(journalResult.Message);
                }

                await _unitOfWork.CommitAsync();



                return OperationResult.SuccessResult(ErpResources.PurchaseInvoice_ApprovedSuccess);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error in ApproveAsync for Purchase Invoice");
                throw;
            }
        }
        private async Task<OperationResult> CreateAsync(PurchaseInvoiceDto dto, List<IFormFile> attachments)
        {
            try
            {
                dto.Status = DocumentStatus.Draft;

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var purchaseInvoiceEntity = _mapper.MapModel<PurchaseInvoiceDto, TbPurchaseInvoice>(dto);

                // Transform Local → UTC 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                purchaseInvoiceEntity.IssueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.IssueDate, orgTimeZone);
                purchaseInvoiceEntity.DueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.DueDate, orgTimeZone);
                purchaseInvoiceEntity.SupplyDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.SupplyDate, orgTimeZone);


                var supplier = await _unitOfWork.TableRepository<TbSupplier>().FindByIdAsync(dto.SupplierId);
                if (supplier == null)
                    return OperationResult.FailureResult(ErpResources.SupplierNotFound);


                purchaseInvoiceEntity.Status = DocumentStatus.Draft;
                purchaseInvoiceEntity.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.PurchaseInvoice);
                purchaseInvoiceEntity.SupplierName = supplier.Name; // Snapshot of supplier name
                purchaseInvoiceEntity.SupplierVATNumber = supplier.VATNumber; // Snapshot of supplier VAT number

                var result = await _unitOfWork.TableRepository<TbPurchaseInvoice>().CreateAsync(purchaseInvoiceEntity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                        item.PurchaseInvoiceId = result.Id;

                    var itemEntities = _mapper.MapList<PurchaseInvoiceItemDto, TbPurchaseInvoiceItem>(dto.Items);
                    await _unitOfWork.TableRepository<TbPurchaseInvoiceItem>().AddRangeAsync(itemEntities);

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
                    return OperationResult.FailureResult(attachmentResult.Message);

                return OperationResult.SuccessResult(result.Id);
            }
            catch (Exception ex)
            {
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

                if (oldPurchaseInvoice.Status == DocumentStatus.Approved)
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_CannotEditApprovedPI);

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var purchaseInvoiceEntity = _mapper.MapModel<PurchaseInvoiceDto, TbPurchaseInvoice>(dto);

                // Transform Local → UTC 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                purchaseInvoiceEntity.IssueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.IssueDate, orgTimeZone);
                purchaseInvoiceEntity.DueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.DueDate, orgTimeZone);
                purchaseInvoiceEntity.SupplyDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.SupplyDate, orgTimeZone);

                var supplier = await _unitOfWork.TableRepository<TbSupplier>().FindByIdAsync(dto.SupplierId);
                if (supplier == null)
                    return OperationResult.FailureResult(ErpResources.SupplierNotFound);

                purchaseInvoiceEntity.Status = DocumentStatus.Draft;
                purchaseInvoiceEntity.SupplierName = supplier.Name; // Snapshot of supplier name
                purchaseInvoiceEntity.SupplierVATNumber = supplier.VATNumber; // Snapshot of supplier VAT number


                var result = await _unitOfWork.TableRepository<TbPurchaseInvoice>().UpdateAsync(purchaseInvoiceEntity);

                await SyncItems(result.Id, dto.Items);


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
                    return OperationResult.FailureResult(attachmentResult.Message);

                return OperationResult.SuccessResult(result.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while updating Purchase Order", ex);
                throw;
            }

        }
        public async Task<IEnumerable<PurchaseInvoiceDto>> GetUnPaidInvoicesBySupplierIdAsync(Guid supplierId)
        {
            try
            {
                var entities = await _unitOfWork.TableRepository<TbPurchaseInvoice>().GetAsync(a => a.SupplierId == supplierId && a.PaymentStatus != PaymentStatus.FullyPaid
                && (a.Status != DocumentStatus.Draft || a.Status != DocumentStatus.Cancelled));

                var dtos =  _mapper.MapList<TbPurchaseInvoice, PurchaseInvoiceDto>(entities);

                // Get Organization TimeZone 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                //  Transform UTC → Local 
                foreach (var dto in dtos)
                {
                    dto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.IssueDate, orgTimeZone);
                    dto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, orgTimeZone);
                    dto.SupplyDate = TimeZoneInfo.ConvertTimeFromUtc(dto.SupplyDate, orgTimeZone);
                }

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error while get supplier invoices by supplier id");
                throw;
            }
        }

        #region Custom Methods
        public async Task<PurchaseInvoicePreviewDto> GetPreviewAsync(Guid invoiceId, bool includePaymentsAndReturns = true)
        {
            try
            {
                // STEP 1: Fetch invoice header sequentially (REQUIRED to avoid DbContext conflicts)
                var invoice = await _unitOfWork.Repository<VwPurchaseInvoiceDetail>().FindAsyncNoTracking(a => a.Id == invoiceId);
                var purchaseInvoiceDto = _mapper.MapModel<VwPurchaseInvoiceDetail, VwPurchaseInvoiceDetailDto>(invoice);

                //  Transform UTC → Local 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                purchaseInvoiceDto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(purchaseInvoiceDto.IssueDate, orgTimeZone);
                purchaseInvoiceDto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(purchaseInvoiceDto.DueDate, orgTimeZone);
                purchaseInvoiceDto.SupplyDate = TimeZoneInfo.ConvertTimeFromUtc(purchaseInvoiceDto.SupplyDate, orgTimeZone);

                var items = await _unitOfWork.TableRepository<TbPurchaseInvoiceItem>().GetAsync(a => a.PurchaseInvoiceId == invoiceId && !a.IsDeleted);
                var itemsDtos = _mapper.MapList<TbPurchaseInvoiceItem, PurchaseInvoiceItemDto>(items).ToList();

                var attachments = await _unitOfWork.TableRepository<TbAttachment>().GetAsync(a => a.ReferenceId == invoiceId);
                var attachmentsDtos = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();

                var preview = new PurchaseInvoicePreviewDto
                {
                    Invoice = purchaseInvoiceDto,
                    Items = _mapper.MapList<TbPurchaseInvoiceItem, PurchaseInvoiceItemDto>(items).ToList(),
                    Attachments = attachmentsDtos,
                };

                if (includePaymentsAndReturns)
                {
                    preview.SupplierPayments = await _paymentService.GetByPurchaseInvoiceIdAsync(invoiceId);
                    preview.PurchaseReturnUsages = await _returnUsageService.GetUsagesByInvoiceAsync(invoiceId);
                }

                return preview;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while preparing the previw model for invoice {invoiceId}");
                throw;
            }
        }

        public async Task<PurchaseInvoicePreviewDto> GetReturnableItemsPreviewAsync(Guid invoiceId, Guid? currentReturnId = null)
        {
            var originalInvoiceDetails = await GetPreviewAsync(invoiceId, includePaymentsAndReturns: false);

            foreach (var item in originalInvoiceDetails.Items)
            {
                var oldReturnedItems = await _unitOfWork
                    .TableRepository<TbPurchaseReturnItem>()
                    .GetAsync(x => x.OriginalInvoiceItemId == item.Id
                                && (!currentReturnId.HasValue || x.PurchaseReturnId != currentReturnId.Value));

                if (oldReturnedItems != null && oldReturnedItems.Any())
                {
                    item.Quantity -= oldReturnedItems.Sum(x => x.ReturnedQuantity);

                    if (item.IsTaxIncluded)
                    {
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

                    decimal discountAmount = item.DiscountType == DiscountType.Percentage
                        ? item.SubTotal * (item.DiscountRate / 100)
                        : item.DiscountRate;

                    item.DiscountAmount = discountAmount;
                    item.TotalPrice = item.SubTotal + item.TaxAmount - discountAmount;
                }
            }

            originalInvoiceDetails.Items.RemoveAll(x => x.Quantity <= 0);

            originalInvoiceDetails.Invoice.SubTotal = originalInvoiceDetails.Items.Sum(x => x.SubTotal);
            originalInvoiceDetails.Invoice.TotalTax = originalInvoiceDetails.Items.Sum(x => x.TaxAmount);
            originalInvoiceDetails.Invoice.TotalDiscount = originalInvoiceDetails.Items.Sum(x => x.DiscountAmount);
            originalInvoiceDetails.Invoice.NetTotal = originalInvoiceDetails.Items.Sum(x => x.TotalPrice);

            return originalInvoiceDetails;
        }
        #endregion


        #region Helper Methods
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
            var taxIds = dto.Items.Where(i => i.TaxId != Guid.Empty)
                                  .Select(i => i.TaxId)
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
                    item.ProductType = product.ProductType;
                }


                //Fill snapshot of unit name
                if (units.TryGetValue(item.UnitId, out var unit))
                {
                    item.UnitOfMeasure = unit.NameAr;  // Snapshot
                }


                if (item.TaxId.HasValue && item.TaxId != Guid.Empty && taxes.TryGetValue(item.TaxId.Value, out var tax))
                {
                    item.TaxRate = tax.Rate;      // Snapshot at time of invoice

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
                var oldItems = (await repo.GetAsync(x => x.PurchaseInvoiceId == purchaseInvoiceId)).ToList();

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
        #endregion
    }
}
