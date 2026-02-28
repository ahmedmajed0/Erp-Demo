using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Sales.SalesReturn;
using BL.Extensions;
using BL.Services.Base;
using Common.Enumerations.CommonEntities;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Enumerations.Purchase.PurchaseReturn;
using Common.StaticClasses;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Customer;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesReturn;
using Domains.Views.Sales.SalesInvoice;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.Sales.SearchDto;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;
using System.Linq.Expressions;

namespace BL.Services.Sales.SalesReturn
{
    public class SalesReturnService : BaseService<TbSalesReturn, SalesReturnDto>, ISalesReturnService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInventoryService _inventoryService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ISalesJournalService _salesJournalService;
        private readonly ICustomerBalanceService _customerBalanceService;
        private readonly ITimeZoneService _timeZoneService; // 
        private readonly IRequestContextService _requestContext; // 

        public SalesReturnService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IInventoryService inventoryService,
            IFileUploadService fileUploadService,
            ISalesJournalService salesJournalService,
            ICustomerBalanceService customerBalanceService,
            ITimeZoneService timeZoneService, 
            IRequestContextService requestContext)
            : base(unitOfWork.TableRepository<TbSalesReturn>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _inventoryService = inventoryService;
            _fileUploadService = fileUploadService;
            _salesJournalService = salesJournalService;
            _customerBalanceService = customerBalanceService;
            _timeZoneService = timeZoneService; 
            _requestContext = requestContext; 
        }

        public async Task<PaginatedDataModel<SalesReturnDto>> GetPageAsync(SalesSearchDto criteriaModel)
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

            Expression<Func<TbSalesReturn, bool>> filter = x => x.IsDeleted == false;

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

                if (searchModel.ReturnStatus.HasValue)
                {
                    filter = filter.And(x => x.Status == searchModel.ReturnStatus.Value);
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
                    filter = filter.And(x => x.ReturnDateUtc >= startUtc);
                }

                if (searchModel.EndDate.HasValue)
                {
                    var endUtc = TimeZoneInfo.ConvertTimeToUtc(searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1), orgTimeZone);
                    //var dateToLocal = searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                    filter = filter.And(x => x.ReturnDateUtc <= endUtc);
                }
            }

            var result = await _unitOfWork.TableRepository<TbSalesReturn>().GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.ReturnDateUtc));

            var dtos = _mapper.MapList<TbSalesReturn, SalesReturnDto>(result.Items);

            foreach (var dto in dtos)
            {
                dto.ReturnDate = TimeZoneInfo.ConvertTimeFromUtc(dto.ReturnDate, orgTimeZone);
            }

            return new PaginatedDataModel<SalesReturnDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }

        public async Task<OperationResult> SalesReturnHandlerAsync(SalesReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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

                if (dto.Items.Count == 0)
                    return OperationResult.FailureResult(ErpResources.PurchaseReturnInvoice_ReturnedQuantityRequired);



                // Validate items if approving
                if (submitAction == SaveActionType.Approve && (dto.Items?.Any() != true))
                {
                    return OperationResult.FailureResult(ErpResources.PurchaseReturnInvoice_CannotApproveWithoutItems);
                }

                OperationResult result = new OperationResult();

                await _unitOfWork.BeginTransactionAsync();

                if (dto.Id == Guid.Empty)
                    result = await CreateAsync(dto);

                else
                    result = await UpdateAsync(dto);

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
                    ? NotifiAndAlertsResources.PurchaseReturn_SavedAsDraft
                    : NotifiAndAlertsResources.PurchaseReturn_Approved;

                return OperationResult.SuccessResult(successMessage);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();  // 
                _logger.Error(ex, "Error in SalesReturnHandlerAsync");
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                var salesReturn = await _unitOfWork.Repository<TbSalesReturn>().FindAsync(x => x.Id == id);

                if (salesReturn == null)
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_NotFound);

                if (salesReturn.Status != InvoiceReturnStatus.Draft)
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_OnlyDraftCanBeApproved);

                salesReturn.Status = InvoiceReturnStatus.Approved;
                await _unitOfWork.TableRepository<TbSalesReturn>().UpdateAsync(salesReturn);

                var items = await _unitOfWork.Repository<TbSalesReturnItem>().GetAsync(a => a.Id == id);
                var itemsDtos = _mapper.MapList<TbSalesReturnItem, SalesReturnItemDto>(items).ToList();

                var inventoryResult = await _inventoryService.AddReturnedSalesItemsToInventoryAsync(salesReturn.WarehouseId, itemsDtos);
                if (!inventoryResult.Success)
                    return OperationResult.FailureResult(inventoryResult.Message);

                var journalResult = await _salesJournalService.CreateSalesReturnEntryAsync(id);
                if (!journalResult.Success)
                    return OperationResult.FailureResult(journalResult.Message);

                return OperationResult.SuccessResult(ErpResources.PurchaseInvoice_ApprovedSuccess);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in ApproveAsync for Sales Invoice");
                return OperationResult.FailureResult(ErpResources.PurchaseInvoice_ApprovedFailed);
            }
        }

        private new async Task<OperationResult> CreateAsync(SalesReturnDto dto)
        {
            try
            {
                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var customer = await _unitOfWork.TableRepository<TbCustomer>().FindByIdAsync(dto.CustomerId);

                var salesReturnEntity = _mapper.MapModel<SalesReturnDto, TbSalesReturn>(dto);

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                salesReturnEntity.ReturnDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.ReturnDate, orgTimeZone);

                salesReturnEntity.ReferenceCode = await GenerateNextReferenceCodeAsync();
                salesReturnEntity.CustomerName = customer.Name;
                salesReturnEntity.CustomerVATNumber = customer.VATNumber;
                salesReturnEntity.Status = InvoiceReturnStatus.Draft;

                var result = await _unitOfWork.TableRepository<TbSalesReturn>().CreateAsync(salesReturnEntity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                    {
                        item.SalesReturnId = result.Id;
                    }

                    var itemEntities = _mapper.MapList<SalesReturnItemDto, TbSalesReturnItem>(dto.Items);
                    await _unitOfWork.TableRepository<TbSalesReturnItem>().AddRangeAsync(itemEntities);
                }

                return OperationResult.SuccessResult(result.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while creating Purchase Invoice", ex);
                throw;
            }
        }

        private new async Task<OperationResult> UpdateAsync(SalesReturnDto dto)
        {

            try
            {
                // first check if he try to update approved Pi
                var oldSalesReturn = await _unitOfWork.TableRepository<TbSalesReturn>().FindAsyncNoTracking(a => a.Id == dto.Id);

                if (oldSalesReturn == null)
                    throw new Exception(ValidationResources.UnexpectedError);

                if (oldSalesReturn.Status == InvoiceReturnStatus.Approved)
                    return OperationResult.FailureResult(ErpResources.PurchaseReturnInvoice_CannotEditApprovedPRI);

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var customer = await _unitOfWork.TableRepository<TbCustomer>().FindByIdAsync(dto.CustomerId);

                var salesReturnEntity = _mapper.MapModel<SalesReturnDto, TbSalesReturn>(dto);

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                salesReturnEntity.ReturnDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.ReturnDate, orgTimeZone);

                salesReturnEntity.CustomerName = customer.Name;
                salesReturnEntity.CustomerVATNumber = customer.VATNumber;

                var result = await _unitOfWork.TableRepository<TbSalesReturn>().UpdateAsync(salesReturnEntity);

                await SyncItems(result.Id, dto.Items);

                return OperationResult.SuccessResult(result.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while updating Sales return", ex);
                throw;
            }

        }

        public async Task<SalesReturnDto> FindWithDetailsAsync(Guid id)
        {
            var dto = new SalesReturnDto();

            var salesReturn = await _unitOfWork.TableRepository<TbSalesReturn>().FindByIdAsync(id);

            if (salesReturn == null)
                throw new NotFoundException("Sales return not found.", _logger);

            dto = _mapper.MapModel<TbSalesReturn, SalesReturnDto>(salesReturn);

            var items = await _unitOfWork.Repository<TbSalesReturnItem>()
                .GetAsync(a => a.SalesReturnId == id);
            dto.Items = _mapper.MapList<TbSalesReturnItem, SalesReturnItemDto>(items).ToList();

            return dto;
        }

        public async Task<SalesReturnFormDto> PrepareInvoiceForReturnAsync(Guid invoiceId)
        {
            try
            {
                var formDto = new SalesReturnFormDto();
                formDto.OriginalInvoiceDetails = await CheckAndUpdateReturnableItems(invoiceId);



                formDto.SalesReturn = new SalesReturnDto
                {
                    OriginalInvoiceId = formDto.OriginalInvoiceDetails.Invoice.Id,
                    CustomerId = formDto.OriginalInvoiceDetails.Invoice.CustomerId,
                    CustomerName = formDto.OriginalInvoiceDetails.Invoice.CustomerName,
                    CustomerVATNumber = formDto.OriginalInvoiceDetails.Invoice.CustomerVATNumber,
                    WarehouseId = formDto.OriginalInvoiceDetails.Invoice.WarehouseId,
                    ReferenceCode = await GenerateNextReferenceCodeAsync(),
                    OrganizationId = formDto.OriginalInvoiceDetails.Invoice.OrganizationId,
                    SubTotal = formDto.OriginalInvoiceDetails.Invoice.SubTotal,
                    TotalTax = formDto.OriginalInvoiceDetails.Invoice.TotalTax,
                    TotalDiscount = formDto.OriginalInvoiceDetails.Invoice.TotalDiscount,
                    NetTotal = formDto.OriginalInvoiceDetails.Invoice.NetTotal,

                    Items = new List<SalesReturnItemDto>()
                };

                return formDto;
            }
            catch (Exception ex)
            {
                _logger.Error("Error while preparing sales return form dto");
                throw new Exception();
            }

        }



        /// <summary>
        /// Helper Methods
        /// </summary>
        private async Task CalculateItemTotals(SalesReturnDto dto)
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

                var originalItem = await _unitOfWork.TableRepository<TbSalesInvoiceItem>().FindAsyncNoTracking(x => x.Id == item.OriginalInvoiceItemId);
                //Fill snapshots

                item.ProductName = originalItem.ProductName;
                item.ProductCode = originalItem.ProductCode ?? "-";
                item.ProductType = originalItem.ProductType;
                item.CostPerUnit = originalItem.CostPerUnit;  // Snapshot of cost price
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
        private async Task SyncItems(Guid salesReturnId, List<SalesReturnItemDto> newItems)
        {
            try
            {
                var repo = _unitOfWork.TableRepository<TbSalesReturnItem>();

                // Get existing items
                var oldItems = (await repo.GetAsync(x => x.SalesReturnId == salesReturnId)).ToList();

                // Insert new items
                var newOnes = newItems.Where(x => x.Id == Guid.Empty).ToList();
                foreach (var item in newOnes)
                {
                    item.SalesReturnId = salesReturnId;
                    var entity = _mapper.MapModel<SalesReturnItemDto, TbSalesReturnItem>(item);
                    await repo.CreateAsync(entity);
                }

                // Update edited items
                var updatedOnes = newItems.Where(x => x.Id != Guid.Empty).ToList();
                foreach (var item in updatedOnes)
                {
                    var entity = _mapper.MapModel<SalesReturnItemDto, TbSalesReturnItem>(item);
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
                _logger.Error("Error while syncing Sales return items", ex);
                throw;
            }
        }

        private InvoiceReturnStatus DetermineStatus(SaveActionType submitAction)
        {
            return submitAction switch
            {
                SaveActionType.Draft => InvoiceReturnStatus.Draft,
                SaveActionType.Approve => InvoiceReturnStatus.Approved,
                _ => throw new ArgumentException("Invalid submit action.", nameof(submitAction))
            };
        }

        public async Task<string> GenerateNextReferenceCodeAsync()
        {
            var prefix = $"{ReferenceCodePrefixes.SalesReturn}{ReferenceCodePrefixes.Separator}";

            var existing = (await _unitOfWork.Repository<TbSalesReturn>()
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

            return $"{ReferenceCodePrefixes.SalesReturn}{ReferenceCodePrefixes.Separator}{nextNumber:D4}";
        }

        private async Task<SalesInvoiceFullDto> CheckAndUpdateReturnableItems(Guid invoiceId)
        {
            SalesInvoiceFullDto salesInvoiceFullDto = new SalesInvoiceFullDto();

            var originalInvoice = await _unitOfWork.Repository<VwSalesInvoiceDetail>().FindAsync(a => a.Id == invoiceId);
            salesInvoiceFullDto.Invoice = _mapper.MapModel<VwSalesInvoiceDetail, VwSalesInvoiceDetailDto>(originalInvoice);

            var originalInvoiceItems = await _unitOfWork.TableRepository<TbSalesInvoiceItem>().GetAsync(a => a.SalesInvoiceId == invoiceId);
            salesInvoiceFullDto.Items = _mapper.MapList<TbSalesInvoiceItem, SalesInvoiceItemDto>(originalInvoiceItems).ToList();

            // update the quantity returnable
            foreach (var item in salesInvoiceFullDto.Items)
            {

                var oldReturnedItems = await _unitOfWork.Repository<TbSalesReturnItem>().GetAsync(x => x.OriginalInvoiceItemId == item.Id);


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

            salesInvoiceFullDto.Items.RemoveAll(x => x.Quantity <= 0);

            // update the totals
            salesInvoiceFullDto.Invoice.SubTotal = salesInvoiceFullDto.Items.Sum(x => x.SubTotal);
            salesInvoiceFullDto.Invoice.TotalTax = salesInvoiceFullDto.Items.Sum(x => x.TaxAmount);
            salesInvoiceFullDto.Invoice.TotalDiscount = salesInvoiceFullDto.Items.Sum(x => x.DiscountAmount);
            salesInvoiceFullDto.Invoice.NetTotal = salesInvoiceFullDto.Items.Sum(x => x.TotalPrice);

            return salesInvoiceFullDto;
        }
    }
}
