using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.CustomerPaymentVoucher;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Contracts.Services.Sales.SalesReturn;
using BL.Extensions;
using BL.Services.Base;
using Common.Enumerations;
using Common.Enumerations.Attachment;
using Common.Enumerations.CommonEntities;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Enumerations.ReferenceCodeCounter;
using Common.StaticClasses;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Attachment;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.Customer;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesReturn;
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Sales.SalesInvoice;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.Search;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;
using System.Linq.Expressions;

namespace BL.Services.Sales.SalesInvoice
{
    public class SalesInvoiceService : BaseService<TbSalesInvoice, SalesInvoiceDto>, ISalesInvoiceService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITimeZoneService _timeZoneService; 
        private readonly IInventoryService _inventoryService;
        private readonly IAttachmentService _attachmentService;
        private readonly IFileUploadService _fileUploadService;
        private readonly IRequestContextService _requestContext;
        private readonly ISalesJournalService _salesJournalService;
        private readonly ISalesReturnUsageService _returnUsageService;
        private readonly IVwCustomerPaymentDetailService _paymentService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;


        public SalesInvoiceService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            ITimeZoneService timeZoneService,
            IInventoryService inventoryService,
            IAttachmentService attachmentService,
            IFileUploadService fileUploadService,
            IRequestContextService requestContext,
            ISalesJournalService salesJournalService,
            ISalesReturnUsageService returnUsageService,
            IVwCustomerPaymentDetailService paymentService,
            IReferenceCodeSequenceService referenceCodeSequenceService)
            : base(unitOfWork.TableRepository<TbSalesInvoice>(), mapper)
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
            _salesJournalService = salesJournalService;
            _referenceCodeSequenceService = referenceCodeSequenceService;
        }

        #region Command methods 
        public async Task<OperationResult> SaveAsync(SalesInvoiceDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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
                if (dto.Items?.Any() != true)
                {
                    return OperationResult.FailureResult(NotifiAndAlertsResources.MustHaveAtLeastOneItem);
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
                    ? ErpResources.SalesInvoice_SavedAsDraft
                    : ErpResources.SalesInvoice_Approved;

                return OperationResult.SuccessResult(successMessage);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while subimit Sales invoice", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                var salesInvoice = await _unitOfWork.TableRepository<TbSalesInvoice>().FindAsync(x => x.Id == id);
                if (salesInvoice == null)
                    return OperationResult.FailureResult(ErpResources.SalesInvoice_NotFound);

                if (salesInvoice.Status != DocumentStatus.Draft)
                    return OperationResult.FailureResult(ErpResources.SalesInvoice_OnlyDraftCanBeApproved);

                await _unitOfWork.BeginTransactionAsync();

                salesInvoice.Status = DocumentStatus.Approved;
                await _unitOfWork.TableRepository<TbSalesInvoice>().UpdateAsync(salesInvoice);

                var items = await _unitOfWork.TableRepository<TbSalesInvoiceItem>().GetAsync(a => a.SalesInvoiceId == id);
                var itemsDtos = _mapper.MapList<TbSalesInvoiceItem, SalesInvoiceItemDto>(items).ToList();

                var inventoryResult = await _inventoryService.DeductSalesItemsFromInventoryAsync(salesInvoice.WarehouseId, itemsDtos);
                if (!inventoryResult.Success)
                {
                    _unitOfWork.Rollback();
                    return OperationResult.FailureResult(inventoryResult.Message);
                }

                var journalResult = await _salesJournalService.CreateSalesInvoiceEntryAsync(id);
                if (!journalResult.Success)
                {
                    _unitOfWork.Rollback();
                    return OperationResult.FailureResult(journalResult.Message);
                }

                return OperationResult.SuccessResult(ErpResources.SalesInvoice_ApprovedSuccess);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in ApproveAsync for Sales Invoice");
                throw;
            }
        }

        private async Task<OperationResult> CreateAsync(SalesInvoiceDto dto, List<IFormFile> attachments)
        {
            try
            {
                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var salesInvoiceEntity = _mapper.MapModel<SalesInvoiceDto, TbSalesInvoice>(dto);

                // Transform Local → UTC 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                salesInvoiceEntity.IssueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.IssueDate, orgTimeZone);
                salesInvoiceEntity.DueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.DueDate, orgTimeZone);
                salesInvoiceEntity.SupplyDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.SupplyDate, orgTimeZone);


                var customer = await _unitOfWork.TableRepository<TbCustomer>().FindByIdAsync(dto.CustomerId);
                if (customer == null)
                    return OperationResult.FailureResult(ErpResources.CustomerNotFound);

                salesInvoiceEntity.Status = DocumentStatus.Draft;
                salesInvoiceEntity.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.SalesInvoice);
                salesInvoiceEntity.CustomerName = customer.Name; // Snapshot of customer name
                salesInvoiceEntity.CustomerVATNumber = customer?.VATNumber; // Snapshot of customer VAT number

                var result = await _unitOfWork.TableRepository<TbSalesInvoice>().CreateAsync(salesInvoiceEntity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                        item.SalesInvoiceId = result.Id;

                    var itemEntities = _mapper.MapList<SalesInvoiceItemDto, TbSalesInvoiceItem>(dto.Items);
                    await _unitOfWork.TableRepository<TbSalesInvoiceItem>().AddRangeAsync(itemEntities);
                }

                // prepare the dto for upload attachments
                var uploadAttachmentDto = new UploadAttachmentsDto
                {
                    ReferenceId = result.Id,
                    ReferenceType = AttachmentReferenceType.SalesInvoice,
                    ExistingAttachments = dto.Attachments,
                    NewAttachments = attachments,
                    UploadPath = UploadFolders.SalesInvoices.Attachments
                };

                var attachmentResult = await _attachmentService.UploadAttachmentsAsync(uploadAttachmentDto);

                if (!attachmentResult.Success)
                    return OperationResult.FailureResult(attachmentResult.Message);

                return OperationResult.SuccessResult(result.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while creating Sales Invoice", ex);
                throw;
            }
        }

        private async Task<OperationResult> UpdateAsync(SalesInvoiceDto dto, List<IFormFile> attachments)
        {

            try
            {
                // first check if he try to update approved Sales Invoice
                var oldSalesInvoice = await _unitOfWork.TableRepository<TbSalesInvoice>().FindAsyncNoTracking(a => a.Id == dto.Id);

                if (oldSalesInvoice == null)
                    return OperationResult.FailureResult(ErpResources.SalesInvoice_NotFound);

                if (oldSalesInvoice.Status == DocumentStatus.Approved)
                    return OperationResult.FailureResult(ErpResources.SalesInvoice_CannotEditApprovedSI);

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var salesInvoiceEntity = _mapper.MapModel<SalesInvoiceDto, TbSalesInvoice>(dto);

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                salesInvoiceEntity.IssueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.IssueDate, orgTimeZone);
                salesInvoiceEntity.DueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.DueDate, orgTimeZone);
                salesInvoiceEntity.SupplyDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.SupplyDate, orgTimeZone);


                var customer = await _unitOfWork.TableRepository<TbCustomer>().FindByIdAsync(dto.CustomerId);
                if (customer == null)
                    return OperationResult.FailureResult(ErpResources.CustomerNotFound);

                salesInvoiceEntity.Status = DocumentStatus.Draft;
                salesInvoiceEntity.CustomerName = customer.Name; // Snapshot of customer name
                salesInvoiceEntity.CustomerVATNumber = customer?.VATNumber; // Snapshot of customer VAT number

                var result = await _unitOfWork.TableRepository<TbSalesInvoice>().UpdateAsync(salesInvoiceEntity);

                await SyncItems(result.Id, dto.Items);

                // prepare the dto for upload attachments
                var uploadAttachmentDto = new UploadAttachmentsDto
                {
                    ReferenceId = result.Id,
                    ReferenceType = AttachmentReferenceType.SalesInvoice,
                    ExistingAttachments = dto.Attachments,
                    NewAttachments = attachments,
                    UploadPath = UploadFolders.SalesInvoices.Attachments
                };


                var attachmentResult = await _attachmentService.UploadAttachmentsAsync(uploadAttachmentDto);

                if (!attachmentResult.Success)
                    return OperationResult.FailureResult(attachmentResult.Message);

                return OperationResult.SuccessResult(result.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while updating Sales invoice", ex);
                throw;
            }

        }
        #endregion


        #region Query Methods
        public async Task<PaginatedDataModel<SalesInvoiceDto>> GetPageAsync(SalesInvoiceSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);


            // Get Organization TimeZone 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

            var searchModel = criteriaModel as SalesInvoiceSearchDto;

            Expression<Func<TbSalesInvoice, bool>> filter = x => x.IsDeleted == false;

            if (searchModel != null)
            {
                if (searchModel.CustomerId.HasValue)
                {
                    filter = filter.And(x => x.CustomerId == searchModel.CustomerId.Value);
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
                    filter = filter.And(x => x.PaymentStatus == searchModel.PaymentStatus.Value && x.Status != DocumentStatus.Draft);
                }


                if (!string.IsNullOrWhiteSpace(searchModel.ReferenceCode))
                {
                    var refTerm = searchModel.ReferenceCode.Trim().ToLower();
                    filter = filter.And(x => x.ReferenceCode != null && x.ReferenceCode.ToLower().Contains(refTerm));
                }

                if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
                {
                    var term = searchModel.SearchTerm.Trim().ToLower();
                    filter = filter.And(x =>
                        (x.CustomerName != null && x.CustomerName.ToLower().Contains(term)));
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

            var result = await _unitOfWork.TableRepository<TbSalesInvoice>().GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.IssueDateUtc));

            var dtos = _mapper.MapList<TbSalesInvoice, SalesInvoiceDto>(result.Items);

            //  Transform UTC → Local 
            foreach (var dto in dtos)
            {
                dto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.IssueDate, orgTimeZone);
                dto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, orgTimeZone);
                dto.SupplyDate = TimeZoneInfo.ConvertTimeFromUtc(dto.SupplyDate, orgTimeZone);
            }

            return new PaginatedDataModel<SalesInvoiceDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }

        public async Task<IEnumerable<SalesInvoiceDto>> GetUnPaidInvoicesByCustomerIdAsync(Guid customerId)
        {
            try
            {
                var entities = await _unitOfWork.TableRepository<TbSalesInvoice>().GetAsync(a => a.CustomerId == customerId && a.PaymentStatus != PaymentStatus.FullyPaid
                && (a.Status == DocumentStatus.Approved));

                var dtos = _mapper.MapList<TbSalesInvoice, SalesInvoiceDto>(entities.OrderByDescending(a => a.DueDateUtc).ThenByDescending(a => a.ReferenceCode));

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
                _logger.Error("Error while get customer invoices by customer id");
                throw;
            }
        }

        public async Task<SalesInvoiceDto> FindWithDetailsByIdAsync(Guid id)
        {
            var dto = new SalesInvoiceDto();

            var salesInvoice = await _unitOfWork.Repository<TbSalesInvoice>().FindAsync(a => a.Id == id);

            if (salesInvoice == null)
                throw new NotFoundException("Sales invoice not found.", _logger);

            dto = _mapper.MapModel<TbSalesInvoice, SalesInvoiceDto>(salesInvoice);

            //  Transform UTC → Local 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
            dto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.IssueDate, orgTimeZone);
            dto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, orgTimeZone);
            dto.SupplyDate = TimeZoneInfo.ConvertTimeFromUtc(dto.SupplyDate, orgTimeZone);

            var items = await _unitOfWork.Repository<TbSalesInvoiceItem>().GetAsync(a => a.SalesInvoiceId == id);
            dto.Items = _mapper.MapList<TbSalesInvoiceItem, SalesInvoiceItemDto>(items).ToList();

            var attachments = await _unitOfWork.Repository<TbAttachment>().GetAsync(a => a.ReferenceId == id);
            dto.Attachments = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();

            return dto;
        }


        public async Task<SalesInvoicePreviewDto> GetPreviewAsync(Guid salesInvoiceId, bool includePaymentsAndReturns = true)
        {
            try
            {
                // STEP 1: Fetch invoice header sequentially (REQUIRED to avoid DbContext conflicts)
                var invoice = await _unitOfWork.Repository<VwSalesInvoiceDetail>().FindAsyncNoTracking(a => a.Id == salesInvoiceId);
                var salesInvoiceDto = _mapper.MapModel<VwSalesInvoiceDetail, VwSalesInvoiceDetailDto>(invoice);

                //  Transform UTC → Local 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                salesInvoiceDto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(salesInvoiceDto.IssueDate, orgTimeZone);
                salesInvoiceDto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(salesInvoiceDto.DueDate, orgTimeZone);
                salesInvoiceDto.SupplyDate = TimeZoneInfo.ConvertTimeFromUtc(salesInvoiceDto.SupplyDate, orgTimeZone);

                var items = await _unitOfWork.TableRepository<TbSalesInvoiceItem>().GetAsync(a => a.SalesInvoiceId == salesInvoiceId && !a.IsDeleted);
                var itemsDtos = _mapper.MapList<TbSalesInvoiceItem, SalesInvoiceItemDto>(items).ToList();

                var attachments = await _unitOfWork.TableRepository<TbAttachment>().GetAsync(a => a.ReferenceId == salesInvoiceId);
                var attachmentsDtos = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();

                var preview = new SalesInvoicePreviewDto
                {
                    Invoice = salesInvoiceDto,
                    Items = _mapper.MapList<TbSalesInvoiceItem, SalesInvoiceItemDto>(items).ToList(),
                    Attachments = attachmentsDtos,
                };

                if (includePaymentsAndReturns)
                {
                    preview.CustomerPayments = await _paymentService.GetBySalesInvoiceIdAsync(salesInvoiceId);
                    preview.SalesReturnUsages = await _returnUsageService.GetUsagesByInvoiceAsync(salesInvoiceId);
                }

                return preview;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while preparing the previw model for sales invoice {salesInvoiceId}");
                throw;
            }
        }

        public async Task<SalesInvoicePreviewDto> GetReturnableItemsPreviewAsync(Guid salesInvoiceId, Guid? currentReturnId = null)
        {
            var originalInvoiceDetails = await GetPreviewAsync(salesInvoiceId, includePaymentsAndReturns: false);

            foreach (var item in originalInvoiceDetails.Items)
            {
                var oldReturnedItems = await _unitOfWork
                    .TableRepository<TbSalesReturnItem>()
                    .GetAsync(x => x.OriginalInvoiceItemId == item.Id
                                && (!currentReturnId.HasValue || x.SalesReturnId != currentReturnId.Value));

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
        private async Task CalculateItemTotals(SalesInvoiceDto dto)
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
                    item.CostPerUnit = (product.PurchasePrice.HasValue) ? product.PurchasePrice.Value : 0;  // Snapshot of cost price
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
        private async Task SyncItems(Guid salesInvoiceId, List<SalesInvoiceItemDto> newItems)
        {
            try
            {
                var repo = _unitOfWork.TableRepository<TbSalesInvoiceItem>();

                // Get existing items
                var oldItems = (await repo.GetAsync(x => x.SalesInvoiceId == salesInvoiceId)).ToList();

                // Insert new items
                var newOnes = newItems.Where(x => x.Id == Guid.Empty).ToList();
                foreach (var item in newOnes)
                {
                    item.SalesInvoiceId = salesInvoiceId;
                    var entity = _mapper.MapModel<SalesInvoiceItemDto, TbSalesInvoiceItem>(item);
                    await repo.CreateAsync(entity);
                }

                // Update edited items
                var updatedOnes = newItems.Where(x => x.Id != Guid.Empty).ToList();
                foreach (var item in updatedOnes)
                {
                    var entity = _mapper.MapModel<SalesInvoiceItemDto, TbSalesInvoiceItem>(item);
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
                _logger.Error("Error while syncing Sales Invoice items", ex);
                throw;
            }
        }
        #endregion

    }
}
