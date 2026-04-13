using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Contracts.Services.Sales.SalesReturn;
using BL.Extensions;
using BL.Services.Base;
using Common.Enumerations;
using Common.Enumerations.CommonEntities;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Enumerations.Purchase.PurchaseReturn;
using Common.Enumerations.ReferenceCodeCounter;
using Common.StaticClasses;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Attachment;
using Domains.Entities.Sales.Customer;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesReturn;
using Domains.Views.Sales.SalesReturn;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.Sales.Search;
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
        private readonly ITimeZoneService _timeZoneService;
        private readonly IInventoryService _inventoryService;
        private readonly IFileUploadService _fileUploadService;
        private readonly IRequestContextService _requestContext;
        private readonly ISalesJournalService _salesJournalService;
        private readonly ISalesReturnUsageService _returnUsageService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public SalesReturnService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            ITimeZoneService timeZoneService,
            IInventoryService inventoryService,
            IFileUploadService fileUploadService,
            IRequestContextService requestContext,
            ISalesJournalService salesJournalService,
            ISalesReturnUsageService returnUsageService,
            IReferenceCodeSequenceService referenceCodeSequenceService)
            : base(unitOfWork.TableRepository<TbSalesReturn>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _requestContext = requestContext;
            _timeZoneService = timeZoneService;
            _inventoryService = inventoryService;
            _fileUploadService = fileUploadService;
            _salesJournalService = salesJournalService;
            _returnUsageService = returnUsageService;
            _referenceCodeSequenceService = referenceCodeSequenceService;
        }

        #region Command methods 
        public async Task<OperationResult> SaveAsync(SalesReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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
                if (dto.Items?.Any() != true)
                {
                    return OperationResult.FailureResult(NotifiAndAlertsResources.MustHaveAtLeastOneItem);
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
                    ? NotifiAndAlertsResources.SalesReturn_SavedAsDraft
                    : NotifiAndAlertsResources.ReturnApprovedSuccessfully;

                return OperationResult.SuccessResult(successMessage);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();  // 
                _logger.Error(ex, "Error in Sales return SaveAsync");
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var salesReturn = await _unitOfWork.TableRepository<TbSalesReturn>().FindAsync(x => x.Id == id);

                if (salesReturn == null)
                    return OperationResult.FailureResult(ErpResources.SalesReturn_NotFound);

                if (salesReturn.Status != DocumentStatus.Draft)
                    return OperationResult.FailureResult(ErpResources.SalesReturn_OnlyDraftCanBeApproved);

                salesReturn.Status = DocumentStatus.Approved;
                await _unitOfWork.TableRepository<TbSalesReturn>().UpdateAsync(salesReturn);

                var items = await _unitOfWork.TableRepository<TbSalesReturnItem>().GetAsync(a => a.Id == id);
                var itemsDtos = _mapper.MapList<TbSalesReturnItem, SalesReturnItemDto>(items).ToList();

                var inventoryResult = await _inventoryService.AddReturnedSalesItemsToInventoryAsync(salesReturn.WarehouseId, itemsDtos);
                if (!inventoryResult.Success)
                {
                    _unitOfWork.Rollback();
                    return OperationResult.FailureResult(inventoryResult.Message);
                }

                var journalResult = await _salesJournalService.CreateSalesReturnEntryAsync(id);
                if (!journalResult.Success)
                {
                    _unitOfWork.Rollback();
                    return OperationResult.FailureResult(journalResult.Message);
                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(NotifiAndAlertsResources.ReturnApprovedSuccessfully);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error in ApproveAsync for Sales return");
                return OperationResult.FailureResult(ErpResources.Return_ApprovedFailed);
            }
        }

        public new async Task<OperationResult> DeleteAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var deleteResult = await _unitOfWork.TableRepository<TbSalesReturn>().DeleteAsync(id);

                var items = await _unitOfWork.TableRepository<TbSalesReturnItem>().GetAsync(a => a.SalesReturnId == id);

                if (items.Any())
                    await _unitOfWork.TableRepository<TbSalesReturnItem>().BulkSoftDeleteAsync(items.Select(x => x.Id));

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(NotifiAndAlertsResources.DeletedSuccessfully);

            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, $"Error while deleting sales return with id {id}");
                return OperationResult.FailureResult(NotifiAndAlertsResources.DeleteFailed);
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

                salesReturnEntity.Status = DocumentStatus.Draft;
                salesReturnEntity.ReturnStatus = InvoiceReturnStatus.Unused;
                salesReturnEntity.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.SalesReturn);
                salesReturnEntity.CustomerName = customer.Name;
                salesReturnEntity.CustomerVATNumber = customer.VATNumber;
                salesReturnEntity.CustomerReferenceCode = customer.ReferenceCode;

                var result = await _unitOfWork.TableRepository<TbSalesReturn>().CreateAsync(salesReturnEntity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                        item.SalesReturnId = result.Id;

                    var itemEntities = _mapper.MapList<SalesReturnItemDto, TbSalesReturnItem>(dto.Items);
                    await _unitOfWork.TableRepository<TbSalesReturnItem>().AddRangeAsync(itemEntities);
                }

                return OperationResult.SuccessResult(result.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while creating Sales return", ex);
                throw;
            }
        }

        private new async Task<OperationResult> UpdateAsync(SalesReturnDto dto)
        {
            try
            {
                var oldSalesReturn = await _unitOfWork.TableRepository<TbSalesReturn>().FindAsyncNoTracking(a => a.Id == dto.Id);

                if (oldSalesReturn == null)
                    throw new Exception(ValidationResources.UnexpectedError);

                if (oldSalesReturn.Status == DocumentStatus.Approved)
                    return OperationResult.FailureResult(ErpResources.SalesReturnInvoice_CannotEditApprovedPRI);

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var salesReturnEntity = _mapper.MapModel<SalesReturnDto, TbSalesReturn>(dto);

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                salesReturnEntity.ReturnDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.ReturnDate, orgTimeZone);

                var customer = await _unitOfWork.TableRepository<TbCustomer>().FindByIdAsync(dto.CustomerId);
                if (customer == null)
                    return OperationResult.FailureResult(ErpResources.CustomerNotFound);

                salesReturnEntity.Status = DocumentStatus.Draft;
                salesReturnEntity.ReturnStatus = InvoiceReturnStatus.Unused;
                salesReturnEntity.CustomerName = customer.Name;
                salesReturnEntity.CustomerVATNumber = customer.VATNumber;
                salesReturnEntity.CustomerReferenceCode = customer.ReferenceCode;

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

        #endregion


        #region Query methods 
        public async Task<PaginatedDataModel<SalesReturnDto>> GetPageAsync(SalesReturnSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            // Get Organization TimeZone 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

            var searchModel = criteriaModel as SalesReturnSearchDto;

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
                    filter = filter.And(x => x.ReturnStatus == searchModel.ReturnStatus.Value);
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
                    filter = filter.And(x => x.ReturnDateUtc >= startUtc);
                }

                if (searchModel.EndDate.HasValue)
                {
                    var endUtc = TimeZoneInfo.ConvertTimeToUtc(searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1), orgTimeZone);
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
        public async Task<SalesReturnPreviewDto> GetPreviewAsync(Guid returnId)
        {
            try
            {

                var salesReturnEntity = await _unitOfWork.Repository<VwSalesReturnDetail>().FindAsyncNoTracking(a => a.Id == returnId);
                var salesReturnDto = _mapper.MapModel<VwSalesReturnDetail, VwSalesReturnDetailDto>(salesReturnEntity);

                //  Transform UTC → Local 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                salesReturnDto.ReturnDate = TimeZoneInfo.ConvertTimeFromUtc(salesReturnDto.ReturnDate, orgTimeZone);


                var itemsEntitis = await _unitOfWork.TableRepository<TbSalesReturnItem>().GetAsync(a => a.SalesReturnId == returnId);
                var itemsDtos = _mapper.MapList<TbSalesReturnItem, SalesReturnItemDto>(itemsEntitis).ToList();


                var attachments = await _unitOfWork.TableRepository<TbAttachment>().GetAsync(a => a.ReferenceId == returnId);
                var attachmentsDtos = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();

                var usages = (await _returnUsageService.GetUsagesBySalesReturnIdAsync(returnId)).ToList();

                // STEP 5: Construct and return the complete preview DTO
                return new SalesReturnPreviewDto
                {
                    SalesReturn = salesReturnDto,
                    Items = itemsDtos,
                    Attachments = attachmentsDtos,
                    Usages = usages
                };
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while preparing the previw model for purchase return {returnId}");
                throw;
            }
        }
        public async Task<SalesReturnDto> FindWithDetailsByIdAsync(Guid id)
        {
            var dto = new SalesReturnDto();

            var salesReturn = await _unitOfWork.TableRepository<TbSalesReturn>().FindByIdAsync(id);

            if (salesReturn == null)
                throw new NotFoundException("Sales return not found.", _logger);

            dto = _mapper.MapModel<TbSalesReturn, SalesReturnDto>(salesReturn);

            //  Transform UTC → Local 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
            dto.ReturnDate = TimeZoneInfo.ConvertTimeFromUtc(dto.ReturnDate, orgTimeZone);

            var items = await _unitOfWork.TableRepository<TbSalesReturnItem>().GetAsync(a => a.SalesReturnId == id);
            dto.Items = _mapper.MapList<TbSalesReturnItem, SalesReturnItemDto>(items).ToList();

            return dto;
        }
        #endregion



        #region Helper Methods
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
        #endregion
    }
}
