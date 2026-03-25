using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Contracts.Services.Sales.SalesQuote;
using BL.Extensions;
using BL.Services.Base;
using Common.Enumerations.Attachment;
using Common.Enumerations.CommonEntities;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Enumerations.ReferenceCodeCounter;
using Common.StaticClasses;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Attachment;
using Domains.Entities.Customer;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesQuote;
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Sales.SalesQuote;
using Shared.DTOs.Sales.SearchDto;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;
using System.Linq.Expressions;

namespace BL.Services.Sales.SalesQuote
{
    public class SalesQuoteService : BaseService<TbSalesQuote, SalesQuoteDto>, ISalesQuoteService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeService _dateTimeService;
        private readonly IAttachmentService _attachmentService;
        private readonly IPurchaseInvoiceService _purchaseInvoiceService;
        private readonly IFileUploadService _fileUploadService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public SalesQuoteService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IDateTimeService dateTimeService,
            IAttachmentService attachmentService,
            IPurchaseInvoiceService purchaseInvoiceService,
            IFileUploadService fileUploadService,
            IReferenceCodeSequenceService referenceCodeSequenceService)
            : base(unitOfWork.TableRepository<TbSalesQuote>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _dateTimeService = dateTimeService;
            _attachmentService = attachmentService;
            _fileUploadService = fileUploadService;
            _purchaseInvoiceService = purchaseInvoiceService;
            _referenceCodeSequenceService = referenceCodeSequenceService;
        }

        public async Task<PaginatedDataModel<SalesQuoteDto>> GetPageAsync(SalesSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            var searchModel = criteriaModel as SalesSearchDto;

            Expression<Func<TbSalesQuote, bool>> filter = x => x.IsDeleted == false;

            if (searchModel != null)
            {

                if (searchModel.WarehouseId.HasValue)
                {
                    filter = filter.And(x => x.WarehouseId == searchModel.WarehouseId.Value);
                }

                if (searchModel.Status.HasValue)
                {
                    filter = filter.And(x => x.Status == searchModel.Status.Value);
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
                    var dateFromLocal = searchModel.StartDate.Value.Date;
                    filter = filter.And(x => x.IssueDate >= dateFromLocal);
                }

                if (searchModel.EndDate.HasValue)
                {
                    var dateToLocal = searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                    filter = filter.And(x => x.IssueDate <= dateToLocal);
                }
            }

            var result = await _unitOfWork.TableRepository<TbSalesQuote>().GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.IssueDate));

            var dtos = _mapper.MapList<TbSalesQuote, SalesQuoteDto>(result.Items);

            return new PaginatedDataModel<SalesQuoteDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }

        public async Task<OperationResult> SalesQuoteHandlerAsync(SalesQuoteDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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
                    return OperationResult.FailureResult(NotifiAndAlertsResources.SalesQuote_CannotApproveWithoutItems);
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
                    ? ErpResources.SalesQuote_SavedAsDraft
                    : ErpResources.SalesQuote_Approved;

                return result;
            }
            catch (Exception ex)
            {
                _logger.Error("Error while subimit InventoryCount", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public async Task<SalesQuoteDto> FindWithDetailsAsync(Guid id)
        {
            var dto = new SalesQuoteDto();

            var salesQuote = await _unitOfWork.Repository<TbSalesQuote>().FindAsync(a => a.Id == id);

            if (salesQuote == null)
                throw new NotFoundException("sales qoute not found.", _logger);

            dto = _mapper.MapModel<TbSalesQuote, SalesQuoteDto>(salesQuote);

            var items = await _unitOfWork.TableRepository<TbSalesQuoteItem>().GetAsync(a => a.SalesQuoteId == id);
            dto.Items = _mapper.MapList<TbSalesQuoteItem, SalesQuoteItemDto>(items).ToList();

            var attachments = await _unitOfWork.TableRepository<TbAttachment>()
                .GetAsync(a => a.ReferenceId == id);

            dto.Attachments = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();

            return dto;
        }
        // Approve existing draft

        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var salesQuote = await _unitOfWork.Repository<TbSalesQuote>().FindAsyncNoTracking(x => x.Id == id);

                if (salesQuote == null)
                    return OperationResult.FailureResult(ErpResources.SalesQuote_NotFound);

                if (salesQuote.Status != DocumentStatus.Draft)
                    return OperationResult.FailureResult(ErpResources.SalesQuote_OnlyDraftCanBeApproved);

                salesQuote.Status = DocumentStatus.Approved;
                await _unitOfWork.TableRepository<TbSalesQuote>().UpdateAsync(salesQuote);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(ErpResources.SalesQuote_ApprovedSuccess);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error in ApproveAsync for Sales quote");
                return OperationResult.FailureResult(ErpResources.SalesQuote_ApprovedFailed);
            }
        }
        public async Task<OperationResult> CreateSalesInvoiceFromQuoteAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var salesQuote = await _unitOfWork.Repository<TbSalesQuote>().FindAsyncNoTracking(x => x.Id == id);

                if (salesQuote == null)
                    return OperationResult.FailureResult(ErpResources.SalesQuote_NotFound);

                if (salesQuote.Status == DocumentStatus.Invoiced)
                    return OperationResult.FailureResult(ErpResources.SalesQuote_CannotApproveConverted);

                salesQuote.Status = DocumentStatus.Invoiced;
                await _unitOfWork.TableRepository<TbSalesQuote>().UpdateAsync(salesQuote);

                // now create copy of sales quote to sales Invoice
                TbSalesInvoice salesInvoice = _mapper.MapModel<TbSalesQuote, TbSalesInvoice>(salesQuote);

                salesInvoice.Id = Guid.Empty;
                salesInvoice.Status = DocumentStatus.Draft;
                salesInvoice.SupplyDateUtc = DateTime.UtcNow;
                salesInvoice.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.SalesInvoice);
                salesInvoice.RemainingAmountToPay = salesQuote.NetTotal;
                salesInvoice.ConvertedFromSalesQuoteId = salesQuote.Id;

                var result = await _unitOfWork.TableRepository<TbSalesInvoice>().CreateAsync(salesInvoice);

                //Copy SQ Items to PurchaseInvoice

                var salesQuoteItems = (await _unitOfWork.TableRepository<TbSalesQuoteItem>().GetAsync(a => a.SalesQuoteId == id && a.IsDeleted == false)).ToList();

                //map to invoice items
                List<TbSalesInvoiceItem> salesInvoiceItems = _mapper.MapList<TbSalesQuoteItem, TbSalesInvoiceItem>(salesQuoteItems).ToList();

                foreach (var item in salesInvoiceItems)
                {
                    item.Id = Guid.Empty;
                    item.SalesInvoiceId = result.Id;
                }

                await _unitOfWork.TableRepository<TbSalesInvoiceItem>().AddRangeAsync(salesInvoiceItems);

                //Copy SQ Attachments to PurchaseInvoice
                var salesQuoteAttachments = (await _unitOfWork.TableRepository<TbAttachment>().GetAsync(a => a.ReferenceId == id && a.IsDeleted == false)).ToList();
                List<TbAttachment> salesInvoiceAttachments = salesQuoteAttachments;

                foreach (var item in salesInvoiceAttachments)
                {
                    item.Id = Guid.Empty;
                    item.ReferenceId = result.Id;
                    item.ReferenceType = AttachmentReferenceType.SalesInvoice;
                }

                await _unitOfWork.TableRepository<TbAttachment>().AddRangeAsync(salesInvoiceAttachments);


                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(ErpResources.SalesQuote_ConvertToInvoiceSuccess);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error in ApproveAsync for PO");
                return OperationResult.FailureResult(ErpResources.SalesQuote_ConvertToInvoiceFailed);
            }
        }

        private async Task<OperationResult> CreateAsync(SalesQuoteDto dto, List<IFormFile> attachments)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var customer = await _unitOfWork.TableRepository<TbCustomer>().FindByIdAsync(dto.CustomerId);

                var entity = _mapper.MapModel<SalesQuoteDto, TbSalesQuote>(dto);
                entity.ReferenceCode = await GenerateNextReferenceCodeAsync();
                entity.CustomerName = customer.Name; // Snapshot of customer name
                entity.CustomerVATNumber = customer?.VATNumber; // Snapshot of customer VAT number

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var result = await _unitOfWork.TableRepository<TbSalesQuote>().CreateAsync(entity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                    {
                        item.SalesQuoteId = result.Id;
                    }

                    var itemEntities = _mapper.MapList<SalesQuoteItemDto, TbSalesQuoteItem>(dto.Items);
                    await _unitOfWork.TableRepository<TbSalesQuoteItem>().AddRangeAsync(itemEntities);
                }

                // prepare the dto for upload attachments
                var uploadAttachmentDto = new UploadAttachmentsDto
                {
                    ReferenceId = result.Id,
                    ReferenceType = AttachmentReferenceType.SalesQuote,
                    ExistingAttachments = dto.Attachments,
                    NewAttachments = attachments,
                    UploadPath = UploadFolders.SalesQuotes.Attachments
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

        private async Task<OperationResult> UpdateAsync(SalesQuoteDto dto, List<IFormFile> attachments)
        {

            try
            {
                await _unitOfWork.BeginTransactionAsync();



                // first check if he try to update approved Sales Quote
                var oldSQ = await _unitOfWork.TableRepository<TbSalesQuote>().FindAsyncNoTracking(a => a.Id == dto.Id);

                if (oldSQ.Status == DocumentStatus.Approved)
                    return OperationResult.FailureResult(ErpResources.SalesQuote_CannotEditApprovedSQ);

                var entity = _mapper.MapModel<SalesQuoteDto, TbSalesQuote>(dto);

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                //get the customer for snapshot data
                var customer = await _unitOfWork.TableRepository<TbCustomer>().FindByIdAsync(dto.CustomerId);
                entity.CustomerName = customer.Name; // Snapshot of customer name
                entity.CustomerVATNumber = customer?.VATNumber; // Snapshot of customer VAT number

                var result = await _unitOfWork.TableRepository<TbSalesQuote>().UpdateAsync(entity);

                await SyncItems(result.Id, dto.Items);


                // prepare the dto for upload attachments
                var uploadAttachmentDto = new UploadAttachmentsDto
                {
                    ReferenceId = result.Id,
                    ReferenceType = AttachmentReferenceType.SalesQuote,
                    ExistingAttachments = dto.Attachments,
                    NewAttachments = attachments,
                    UploadPath = UploadFolders.SalesQuotes.Attachments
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

        private async Task SyncItems(Guid salesQuoteId, List<SalesQuoteItemDto> newItems)
        {
            try
            {
                var repo = _unitOfWork.TableRepository<TbSalesQuoteItem>();

                // Get existing items
                var oldItems = (await repo.GetAsync(x => x.SalesQuoteId == salesQuoteId)).ToList();

                // Insert new items
                var newOnes = newItems.Where(x => x.Id == Guid.Empty).ToList();
                foreach (var item in newOnes)
                {
                    item.SalesQuoteId = salesQuoteId;
                    var entity = _mapper.MapModel<SalesQuoteItemDto, TbSalesQuoteItem>(item);
                    await repo.CreateAsync(entity);
                }

                // Update edited items
                var updatedOnes = newItems.Where(x => x.Id != Guid.Empty).ToList();
                foreach (var item in updatedOnes)
                {
                    var entity = _mapper.MapModel<SalesQuoteItemDto, TbSalesQuoteItem>(item);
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
                _logger.Error("Error while syncing sales quote items", ex);
                throw;
            }
        }

        /// <summary>
        /// Calculates item-level and invoice-level totals (SubTotal, Tax, Discount, NetTotal)
        /// </summary>
        private async Task CalculateItemTotals(SalesQuoteDto dto)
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
                }


                //Fill snapshot of unit name
                if (units.TryGetValue(item.UnitId, out var unit))
                {
                    item.UnitOfMeasure = unit.NameAr;  // Snapshot
                }


                if (item.TaxId != Guid.Empty && taxes.TryGetValue(item.TaxId, out var tax))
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
            var prefix = $"{ReferenceCodePrefixes.SalesQuote}{ReferenceCodePrefixes.Separator}";

            var existing = (await _unitOfWork.Repository<TbPurchaseInvoice>()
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

            return $"{ReferenceCodePrefixes.SalesQuote}{ReferenceCodePrefixes.Separator}{nextNumber:D4}";
        }
    }
}
