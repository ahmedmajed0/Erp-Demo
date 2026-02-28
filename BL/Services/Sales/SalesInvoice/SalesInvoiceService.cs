using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Extensions;
using BL.Services.Base;
using Common.Enumerations.Attachment;
using Common.Enumerations.CommonEntities;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.StaticClasses;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Attachment;
using Domains.Entities.Customer;
using Domains.Entities.Product;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SearchDto;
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
        private readonly IDateTimeService _dateTimeService;
        private readonly IInventoryService _inventoryService;
        private readonly IAttachmentService _attachmentService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ISalesJournalService _salesJournalService;
        private readonly ITimeZoneService _timeZoneService; //
        private readonly IRequestContextService _requestContext; // 


        public SalesInvoiceService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IDateTimeService dateTimeService,
            IInventoryService inventoryService,
            IAttachmentService attachmentService,
            IFileUploadService fileUploadService,
            ISalesJournalService salesJournalService,
            ITimeZoneService timeZoneService, // 
           IRequestContextService requestContext) // 
            : base(unitOfWork.TableRepository<TbSalesInvoice>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _dateTimeService = dateTimeService;
            _inventoryService = inventoryService;
            _attachmentService = attachmentService;
            _fileUploadService = fileUploadService;
            _salesJournalService = salesJournalService;
            _timeZoneService = timeZoneService; // 
            _requestContext = requestContext; // 
        }


        public async Task<PaginatedDataModel<SalesInvoiceDto>> GetPageAsync(SalesSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);


            // Get Organization TimeZone 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

            var searchModel = criteriaModel as SalesSearchDto;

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
                    //var dateFromLocal = searchModel.StartDate.Value.Date;
                    filter = filter.And(x => x.IssueDateUtc >= startUtc);
                }

                if (searchModel.EndDate.HasValue)
                {
                    var endUtc = TimeZoneInfo.ConvertTimeToUtc(searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1), orgTimeZone);
                    //var dateToLocal = searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1);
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

        public async Task<OperationResult> SalesInvoiceHandlerAsync(SalesInvoiceDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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
                    return OperationResult.FailureResult(ErpResources.SalesInvoice_CannotApproveWithoutItems);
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
                _logger.Error("Error while subimit InventoryCount", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public async Task<IEnumerable<SalesInvoiceDto>> GetUnPaidInvoicesByCustomerIdAsync(Guid customerId)
        {
            try
            {
                var entities = await _unitOfWork.TableRepository<TbSalesInvoice>().GetAsync(a => a.CustomerId == customerId && a.PaymentStatus != PaymentStatus.FullyPaid
                && (a.Status != DocumentStatus.Draft || a.Status != DocumentStatus.Cancelled));

                var dtos =  _mapper.MapList<TbSalesInvoice, SalesInvoiceDto>(entities);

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
        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                var salesInvoice = await _unitOfWork.Repository<TbSalesInvoice>().FindAsync(x => x.Id == id);
                if (salesInvoice == null)
                    return OperationResult.FailureResult(ErpResources.SalesInvoice_NotFound);

                if (salesInvoice.Status != DocumentStatus.Draft)
                    return OperationResult.FailureResult(ErpResources.SalesInvoice_OnlyDraftCanBeApproved);

                salesInvoice.Status = DocumentStatus.Approved;
                await _unitOfWork.TableRepository<TbSalesInvoice>().UpdateAsync(salesInvoice);

                var items = await _unitOfWork.Repository<TbSalesInvoiceItem>().GetAsync(a => a.SalesInvoiceId == id);
                var itemsDtos = _mapper.MapList<TbSalesInvoiceItem, SalesInvoiceItemDto>(items).ToList();

                var inventoryResult = await _inventoryService.DeductSalesItemsFromInventoryAsync(salesInvoice.WarehouseId, itemsDtos);
                if (!inventoryResult.Success)
                    return OperationResult.FailureResult(inventoryResult.Message);

                var journalResult = await _salesJournalService.CreateSalesInvoiceEntryAsync(id);
                if (!journalResult.Success)
                    return OperationResult.FailureResult(journalResult.Message);

                return OperationResult.SuccessResult(ErpResources.SalesInvoice_ApprovedSuccess);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in ApproveAsync for Purchase Invoice");
                throw;
            }
        }

        private async Task<OperationResult> CreateAsync(SalesInvoiceDto dto, List<IFormFile> attachments)
        {
            try
            {
                var customer = await _unitOfWork.TableRepository<TbCustomer>().FindByIdAsync(dto.CustomerId);

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var salesInvoiceEntity = _mapper.MapModel<SalesInvoiceDto, TbSalesInvoice>(dto);

                // Transform Local → UTC 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                salesInvoiceEntity.IssueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.IssueDate, orgTimeZone);
                salesInvoiceEntity.DueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.DueDate, orgTimeZone);
                salesInvoiceEntity.SupplyDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.SupplyDate, orgTimeZone);


                salesInvoiceEntity.ReferenceCode = await GenerateNextReferenceCodeAsync();
                salesInvoiceEntity.CustomerName = customer.Name; // Snapshot of customer name
                salesInvoiceEntity.CustomerVATNumber = customer?.VATNumber; // Snapshot of customer VAT number
                salesInvoiceEntity.Status = DocumentStatus.Draft;

                var result = await _unitOfWork.TableRepository<TbSalesInvoice>().CreateAsync(salesInvoiceEntity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                    {
                        item.SalesInvoiceId = result.Id;
                    }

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
                // first check if he try to update approved Pi
                var oldSalesInvoice = await _unitOfWork.TableRepository<TbSalesInvoice>().FindAsyncNoTracking(a => a.Id == dto.Id);

                if (oldSalesInvoice == null)
                    return OperationResult.FailureResult(ErpResources.SalesInvoice_NotFound);

                if (oldSalesInvoice.Status == DocumentStatus.Approved)
                    return OperationResult.FailureResult(ErpResources.SalesInvoice_CannotEditApprovedSI);


                var customer = await _unitOfWork.TableRepository<TbCustomer>().FindByIdAsync(dto.CustomerId);


                var salesInvoiceEntity = _mapper.MapModel<SalesInvoiceDto, TbSalesInvoice>(dto);

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                salesInvoiceEntity.IssueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.IssueDate, orgTimeZone);
                salesInvoiceEntity.DueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.DueDate, orgTimeZone);
                salesInvoiceEntity.SupplyDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.SupplyDate, orgTimeZone);

                salesInvoiceEntity.CustomerName = customer.Name; // Snapshot of customer name
                salesInvoiceEntity.CustomerVATNumber = customer?.VATNumber; // Snapshot of customer VAT number

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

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

        public async Task<SalesInvoiceDto> FindWithDetailsAsync(Guid id)
        {
            var dto = new SalesInvoiceDto();

            var salesInvoice = await _unitOfWork.Repository<TbSalesInvoice>().FindAsync(a => a.Id == id);

            if (salesInvoice == null)
                throw new NotFoundException("Sales invoice not found.", _logger);

            dto = _mapper.MapModel<TbSalesInvoice, SalesInvoiceDto>(salesInvoice);

            var items = await _unitOfWork.Repository<TbSalesInvoiceItem>()
                .GetAsync(a => a.SalesInvoiceId == id);
            dto.Items = _mapper.MapList<TbSalesInvoiceItem, SalesInvoiceItemDto>(items).ToList();

            var attachments = await _unitOfWork.Repository<TbAttachment>()
                .GetAsync(a => a.ReferenceId == id);

            dto.Attachments = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();

            return dto;
        }



        /// <summary>
        /// Helper Methods
        /// </summary>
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
                    item.UnitOfMeasure = unit.TitleAr;  // Snapshot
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


        public async Task<string> GenerateNextReferenceCodeAsync()
        {
            var prefix = $"{ReferenceCodePrefixes.SalesInvoice}{ReferenceCodePrefixes.Separator}";

            var existing = (await _unitOfWork.Repository<TbSalesInvoice>()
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

            return $"{ReferenceCodePrefixes.SalesInvoice}{ReferenceCodePrefixes.Separator}{nextNumber:D4}";
        }
    }
}
