using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Extensions;
using BL.Services.Base;
using Common.Enumerations.CommonEntities;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Enumerations.Purchase.PurchaseReturn;
using Common.Enumerations.ReferenceCodeCounter;
using Common.StaticClasses;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Attachment;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Supplier;
using Domains.Views.Purchase.PurchaseReturn;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.Search;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;
using System.Linq.Expressions;
using static Shared.GeneralModels.Permissions.OrganizationPermissions;

namespace BL.Services.Purchase.PurchaseReturn
{

    public class PurchaseReturnService : BaseService<TbPurchaseReturn, PurchaseReturnDto>, IPurchaseReturnService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITimeZoneService _timeZoneService; 
        private readonly IInventoryService _inventoryService;
        private readonly IFileUploadService _fileUploadService;
        private readonly IRequestContextService _requestContext;
        private readonly IPurchaseJournalService _purchaseJournalService;
        private readonly IPurchaseInvoiceService _purchaseInvoiceService;
        private readonly IPurchaseReturnUsageService _returnUsageService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public PurchaseReturnService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            ITimeZoneService timeZoneService,
            IInventoryService inventoryService,
            IFileUploadService fileUploadService,
            IRequestContextService requestContext,
            IPurchaseInvoiceService purchaseInvoiceService,
            IPurchaseJournalService purchaseJournalService,
            IPurchaseReturnUsageService returnUsageService,
            IReferenceCodeSequenceService referenceCodeSequenceService)
            : base(unitOfWork.TableRepository<TbPurchaseReturn>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _requestContext = requestContext;
            _timeZoneService = timeZoneService;
            _inventoryService = inventoryService;
            _fileUploadService = fileUploadService;
            _returnUsageService = returnUsageService;
            _purchaseInvoiceService = purchaseInvoiceService;
            _purchaseJournalService = purchaseJournalService;
            _referenceCodeSequenceService = referenceCodeSequenceService;
        }

        public async Task<PaginatedDataModel<PurchaseReturnDto>> GetPageAsync(PurchaseReturnSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            // Get Organization TimeZone 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

            var searchModel = criteriaModel as PurchaseReturnSearchDto;

            Expression<Func<TbPurchaseReturn, bool>> filter = x => x.IsDeleted == false;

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

                if (searchModel.ReturnStatus.HasValue)
                {
                    filter = filter.And(x => x.ReturnStatus == searchModel.ReturnStatus.Value);
                }


                if (!string.IsNullOrWhiteSpace(searchModel.ReferenceCode))
                {
                    var refTerm = searchModel.ReferenceCode.Trim().ToLower();
                    filter = filter.And(x => x.ReferenceCode != null && x.ReferenceCode.ToLower().Contains(refTerm));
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

            var result = await _unitOfWork.TableRepository<TbPurchaseReturn>().GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.ReturnDateUtc).ThenByDescending(x => x.ReferenceCode));

            var dtos = _mapper.MapList<TbPurchaseReturn, PurchaseReturnDto>(result.Items);

            //  Transform UTC → Local 
            foreach (var dto in dtos)
                dto.ReturnDate = TimeZoneInfo.ConvertTimeFromUtc(dto.ReturnDate, orgTimeZone);

            return new PaginatedDataModel<PurchaseReturnDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }
        public async Task<OperationResult> SaveAsync(PurchaseReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error in PurchaseReturnHandlerAsync");
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var purchaseReturn = await _unitOfWork.TableRepository<TbPurchaseReturn>().FindAsync(x => x.Id == id);

                if (purchaseReturn == null)
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_NotFound);

                if (purchaseReturn.Status != DocumentStatus.Draft)
                    return OperationResult.FailureResult(ErpResources.PurchaseInvoice_OnlyDraftCanBeApproved);

                purchaseReturn.Status = DocumentStatus.Approved;
                await _unitOfWork.TableRepository<TbPurchaseReturn>().UpdateAsync(purchaseReturn);

                var items = await _unitOfWork.TableRepository<TbPurchaseReturnItem>().GetAsync(a => a.Id == id);
                var itemsDtos = _mapper.MapList<TbPurchaseReturnItem, PurchaseReturnItemDto>(items).ToList();

                var inventoryResult = await _inventoryService.DeductReturnedItemsToInventoryAsync(purchaseReturn.WarehouseId, itemsDtos);
                if (!inventoryResult.Success)
                    return OperationResult.FailureResult(inventoryResult.Message);

                var journalResult = await _purchaseJournalService.CreatePurchaseReturnEntryAsync(id);

                if (!journalResult.Success)
                    return OperationResult.FailureResult(journalResult.Message);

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


        public new async Task<OperationResult> DeleteAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var deleteResult = await _unitOfWork.TableRepository<TbPurchaseReturn>().DeleteAsync(id);

                var items = await _unitOfWork.TableRepository<TbPurchaseReturnItem>().GetAsync(a => a.PurchaseReturnId == id);

                if (items.Any())
                    await _unitOfWork.TableRepository<TbPurchaseReturnItem>().BulkSoftDeleteAsync(items.Select(x => x.Id));

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(NotifiAndAlertsResources.DeletedSuccessfully);

            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, $"Error while deleting purchase return with id {id}");
                return OperationResult.FailureResult(NotifiAndAlertsResources.DeleteFailed);
            }
        }

        private new async Task<OperationResult> CreateAsync(PurchaseReturnDto dto)
        {
            try
            {
                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var purchaseReturnEntity = _mapper.MapModel<PurchaseReturnDto, TbPurchaseReturn>(dto);

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                purchaseReturnEntity.ReturnDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.ReturnDate, orgTimeZone);

                var supplier = await _unitOfWork.TableRepository<TbSupplier>().FindByIdAsync(dto.SupplierId);
                if (supplier == null)
                    return OperationResult.FailureResult(ErpResources.SupplierNotFound);

                purchaseReturnEntity.Status = DocumentStatus.Draft;
                purchaseReturnEntity.ReturnStatus = InvoiceReturnStatus.Unused;
                purchaseReturnEntity.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.PurchaseReturn);
                purchaseReturnEntity.SupplierName = supplier.Name; // Snapshot of supplier name
                purchaseReturnEntity.SupplierVATNumber = supplier.VATNumber; // Snapshot of supplier VAT number
                purchaseReturnEntity.SupplierReferenceCode = supplier.ReferenceCode; // Snapshot of supplier ReferenceCode

                var result = await _unitOfWork.TableRepository<TbPurchaseReturn>().CreateAsync(purchaseReturnEntity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                        item.PurchaseReturnId = result.Id;

                    var itemEntities = _mapper.MapList<PurchaseReturnItemDto, TbPurchaseReturnItem>(dto.Items);
                    await _unitOfWork.TableRepository<TbPurchaseReturnItem>().AddRangeAsync(itemEntities);
                }

                return OperationResult.SuccessResult(result.Id);
            }
            catch (Exception ex)
            {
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

                if (oldPurchaseReturn.Status == DocumentStatus.Approved)
                    return OperationResult.FailureResult(ErpResources.PurchaseReturnInvoice_CannotEditApprovedPRI);

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var purchaseReturnEntity = _mapper.MapModel<PurchaseReturnDto, TbPurchaseReturn>(dto);

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                purchaseReturnEntity.ReturnDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.ReturnDate, orgTimeZone);

                var supplier = await _unitOfWork.TableRepository<TbSupplier>().FindByIdAsync(dto.SupplierId);
                if (supplier == null)
                    return OperationResult.FailureResult(ErpResources.SupplierNotFound);

                purchaseReturnEntity.Status = DocumentStatus.Draft;
                purchaseReturnEntity.ReturnStatus = InvoiceReturnStatus.Unused;
                purchaseReturnEntity.SupplierName = supplier.Name; // Snapshot of supplier name
                purchaseReturnEntity.SupplierVATNumber = supplier.VATNumber; // Snapshot of supplier VAT number
                purchaseReturnEntity.SupplierReferenceCode = supplier.ReferenceCode; // Snapshot of supplier ReferenceCode

                var result = await _unitOfWork.TableRepository<TbPurchaseReturn>().UpdateAsync(purchaseReturnEntity);

                await SyncItems(result.Id, dto.Items);

                return OperationResult.SuccessResult(result.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while updating Purchase Order", ex);
                throw;
            }
        }

        public new async Task<PurchaseReturnDto> FindByIdAsync(Guid id)
        {
            var dto = new PurchaseReturnDto();

            var purchaseReturn = await _unitOfWork.TableRepository<TbPurchaseReturn>().FindByIdAsync(id);

            if (purchaseReturn == null)
                throw new NotFoundException("Purchase invoice not found.", _logger);

            dto = _mapper.MapModel<TbPurchaseReturn, PurchaseReturnDto>(purchaseReturn);
            //  Transform UTC → Local 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
            dto.ReturnDate = TimeZoneInfo.ConvertTimeFromUtc(dto.ReturnDate, orgTimeZone);

            var items = await _unitOfWork.TableRepository<TbPurchaseReturnItem>()
                .GetAsync(a => a.PurchaseReturnId == id);
            dto.Items = _mapper.MapList<TbPurchaseReturnItem, PurchaseReturnItemDto>(items).ToList();

            return dto;
        }

        public async Task<PurchaseReturnPreviewDto> GetPreviewAsync(Guid returnId)
        {
            try
            {

                var purchaseReturnEntity = await _unitOfWork.Repository<VwPurchaseReturnDetail>().FindAsyncNoTracking(a => a.Id == returnId);
                var purchaseReturnDto = _mapper.MapModel<VwPurchaseReturnDetail, VwPurchaseReturnDetailDto>(purchaseReturnEntity);

                //  Transform UTC → Local 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                purchaseReturnDto.ReturnDate = TimeZoneInfo.ConvertTimeFromUtc(purchaseReturnDto.ReturnDate, orgTimeZone);


                var itemsEntitis =  await _unitOfWork.TableRepository<TbPurchaseReturnItem>().GetAsync(a => a.PurchaseReturnId == returnId);
                var itemsDtos = _mapper.MapList<TbPurchaseReturnItem, PurchaseReturnItemDto>(itemsEntitis).ToList();


                var attachments = await _unitOfWork.TableRepository<TbAttachment>().GetAsync(a => a.ReferenceId == returnId);
                var attachmentsDtos = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();

                var usages = (await _returnUsageService.GetUsagesByPurchaseReturnIdAsync(returnId)).ToList();

                // STEP 5: Construct and return the complete preview DTO
                return new PurchaseReturnPreviewDto
                {
                    PurchaseReturn = purchaseReturnDto,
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



        #region Helper Methods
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
                item.ProductType = originalItem.ProductType;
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

        #endregion
    }
}
