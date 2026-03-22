using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Extensions;
using BL.Services.Base;
using Common.Enumerations.Attachment;
using Common.Enumerations.CommonEntities;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Enumerations.ReferenceCodeCounter;
using Common.StaticClasses;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Attachment;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Supplier;
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Domains.Views.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.Search;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;
using System.Linq.Expressions;

namespace BL.Services.Purchase.PurchaseOrder
{
    public class PurchaseOrderService : BaseService<TbPurchaseOrder, PurchaseOrderDto>, IPurchaseOrderService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITimeZoneService _timeZoneService; 
        private readonly IAttachmentService _attachmentService;
        private readonly IFileUploadService _fileUploadService;
        private readonly IRequestContextService _requestContext;
        private readonly IPurchaseInvoiceService _purchaseInvoiceService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public PurchaseOrderService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            ITimeZoneService timeZoneService,
            IAttachmentService attachmentService,
            IFileUploadService fileUploadService,
            IRequestContextService requestContext,
            IPurchaseInvoiceService purchaseInvoiceService,
            IReferenceCodeSequenceService referenceCodeSequenceService)
            : base(unitOfWork.TableRepository<TbPurchaseOrder>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _requestContext = requestContext;
            _timeZoneService = timeZoneService;
            _attachmentService = attachmentService;
            _fileUploadService = fileUploadService;
            _purchaseInvoiceService = purchaseInvoiceService;
            _referenceCodeSequenceService = referenceCodeSequenceService;
        }

        public async Task<PaginatedDataModel<PurchaseOrderDto>> GetPageAsync(PurchaseOrderSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);


            // Get Organization TimeZone 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

            var searchModel = criteriaModel as PurchaseOrderSearchDto;

            Expression<Func<TbPurchaseOrder, bool>> filter = x => x.IsDeleted == false;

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

                if (!string.IsNullOrWhiteSpace(searchModel.ReferenceCode))
                {
                    var refTerm = searchModel.ReferenceCode.Trim().ToLower();
                    filter = filter.And(x => x.ReferenceCode != null && x.ReferenceCode.ToLower().Contains(refTerm));
                }

                if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
                {
                    var term = searchModel.SearchTerm.Trim().ToLower();
                    filter = filter.And(x =>
                        (x.ReferenceCode != null && x.ReferenceCode.ToLower().Contains(term)) ||
                        (x.SupplierName != null && x.SupplierName.ToLower().Contains(term)));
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

            var result = await _unitOfWork.TableRepository<TbPurchaseOrder>().GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.IssueDateUtc));

            var dtos = _mapper.MapList<TbPurchaseOrder, PurchaseOrderDto>(result.Items);

            //  Transform UTC → Local 
            foreach (var dto in dtos)
            {
                dto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.IssueDate, orgTimeZone);
                dto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, orgTimeZone);
            }

            return new PaginatedDataModel<PurchaseOrderDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }

        public async Task<OperationResult> SaveAsync(PurchaseOrderDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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

                await _unitOfWork.BeginTransactionAsync();


                // Determine and set status
                dto.Status = DetermineStatus(submitAction);

                OperationResult result = new OperationResult();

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
                string msg = submitAction == SaveActionType.Draft
                    ? NotifiAndAlertsResources.PurchaseOrder_SavedAsDraft
                    : NotifiAndAlertsResources.PurchaseOrder_Approved;

                return result;
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while subimit Purchase Order", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public new  async Task<PurchaseOrderDto> FindByIdAsync(Guid id)
        {
            var dto = new PurchaseOrderDto();

            var purchaseOrder = await _unitOfWork.TableRepository<TbPurchaseOrder>().FindAsync(a => a.Id == id);

            if (purchaseOrder == null)
                throw new NotFoundException("Purchase order not found.", _logger);

            dto = _mapper.MapModel<TbPurchaseOrder, PurchaseOrderDto>(purchaseOrder);

            //  Transform UTC → Local 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
            dto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.IssueDate, orgTimeZone);
            dto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, orgTimeZone);

            var items = await _unitOfWork.TableRepository<TbPurchaseOrderItem>().GetAsync(a => a.PurchaseOrderId == id);
            dto.Items = _mapper.MapList<TbPurchaseOrderItem, PurchaseOrderItemDto>(items).ToList();

            var attachments = await _unitOfWork.TableRepository<TbAttachment>().GetAsync(a => a.ReferenceId == id);

            dto.Attachments = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();

            return dto;
        }
        public async Task<OperationResult> ApproveAsync(Guid id)
        {
            try
            {
                var purchaseOrder = await _unitOfWork.TableRepository<TbPurchaseOrder>().FindAsync(x => x.Id == id);

                if (purchaseOrder == null)
                    return OperationResult.FailureResult(ErpResources.PurchaseOrder_NotFound);

                if (purchaseOrder.Status != PurchaseOrderStatus.Draft)
                    return OperationResult.FailureResult(ErpResources.PurchaseOrder_OnlyDraftCanBeApproved);

                purchaseOrder.Status = PurchaseOrderStatus.Approved;
                await _unitOfWork.TableRepository<TbPurchaseOrder>().UpdateAsync(purchaseOrder);

                return OperationResult.SuccessResult(ErpResources.PurchaseOrder_ApprovedSuccess);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error in ApproveAsync for Purchase Order with id {id}");
                return OperationResult.FailureResult(ErpResources.PurchaseOrder_ApprovedFailed);
            }
        }
        public async Task<OperationResult> ConvertToInvoiceAsync(Guid id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var purchaseOrder = await _unitOfWork.TableRepository<TbPurchaseOrder>().FindAsyncNoTracking(x => x.Id == id);

                if (purchaseOrder == null)
                    return OperationResult.FailureResult(ErpResources.PurchaseOrder_NotFound);

                if (purchaseOrder.Status == PurchaseOrderStatus.Invoiced)
                    return OperationResult.FailureResult(ErpResources.PurchaseOrder_CannotApproveInvoiced);

                purchaseOrder.Status = PurchaseOrderStatus.Invoiced;
                await _unitOfWork.TableRepository<TbPurchaseOrder>().UpdateAsync(purchaseOrder);

                // now create copy of PO to Purchase Invoice
                TbPurchaseInvoice purchaseInvoice = _mapper.MapModel<TbPurchaseOrder, TbPurchaseInvoice>(purchaseOrder);

                purchaseInvoice.Id = Guid.Empty;
                purchaseInvoice.Status = DocumentStatus.Draft;
                purchaseInvoice.SupplyDateUtc = DateTime.UtcNow;
                purchaseInvoice.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.PurchaseInvoice);
                purchaseInvoice.RemainingAmountToPay = purchaseOrder.NetTotal;
                purchaseInvoice.ConvertedFromPOId = purchaseOrder.Id;

                var result = await _unitOfWork.TableRepository<TbPurchaseInvoice>().CreateAsync(purchaseInvoice);

                //Copy purchase Order Items to Purchase Invoice Items

                var purchaseOrderItems = (await _unitOfWork.TableRepository<TbPurchaseOrderItem>().GetAsync(a => a.PurchaseOrderId == id && a.IsDeleted == false)).ToList();

                //map to invoice items
                List<TbPurchaseInvoiceItem> purchaseInvoiceItems = _mapper.MapList<TbPurchaseOrderItem, TbPurchaseInvoiceItem>(purchaseOrderItems).ToList();

                foreach (var item in purchaseInvoiceItems)
                {
                    item.Id = Guid.Empty;
                    item.InvoiceId = result.Id;
                }

                await _unitOfWork.TableRepository<TbPurchaseInvoiceItem>().AddRangeAsync(purchaseInvoiceItems);

                //Copy PurchaseOrder Attachments to PurchaseInvoice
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
                var purchaseOrderEntity = _mapper.MapModel<PurchaseOrderDto, TbPurchaseOrder>(dto);

                // Transform Local → UTC 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                purchaseOrderEntity.IssueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.IssueDate, orgTimeZone);
                purchaseOrderEntity.DueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.DueDate, orgTimeZone);


                var supplier = await _unitOfWork.TableRepository<TbSupplier>().FindByIdAsync(dto.SupplierId);
                if(supplier == null)
                    return OperationResult.FailureResult(ErpResources.SupplierNotFound);

                purchaseOrderEntity.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.PurchaseOrder);
                purchaseOrderEntity.Status = PurchaseOrderStatus.Draft;
                purchaseOrderEntity.SupplierName = supplier.Name; // Snapshot of supplier name
                purchaseOrderEntity.SupplierVATNumber = supplier.VATNumber; // Snapshot of supplier VAT number


                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var purchaseOrderResult = await _unitOfWork.TableRepository<TbPurchaseOrder>().CreateAsync(purchaseOrderEntity);

                if (dto.Items != null && dto.Items.Any())
                {
                    foreach (var item in dto.Items)
                        item.PurchaseOrderId = purchaseOrderResult.Id;

                    var itemEntities = _mapper.MapList<PurchaseOrderItemDto, TbPurchaseOrderItem>(dto.Items);
                    await _unitOfWork.TableRepository<TbPurchaseOrderItem>().AddRangeAsync(itemEntities);
                }

                // prepare the dto for upload attachments
                var uploadAttachmentDto = new UploadAttachmentsDto
                {
                    ReferenceId = purchaseOrderResult.Id,
                    ReferenceType = AttachmentReferenceType.PurchaseOrder,
                    ExistingAttachments = dto.Attachments,
                    NewAttachments = attachments,
                    UploadPath = UploadFolders.PurchaseOrders.Attachments
                };

                var attachmentResult = await _attachmentService.UploadAttachmentsAsync(uploadAttachmentDto);
                if (!attachmentResult.Success)
                    return OperationResult.FailureResult(attachmentResult.Message);


                return OperationResult.SuccessResult(id: purchaseOrderResult.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while creating Purchase Order", ex);
                throw;
            }
        }
        private async Task<OperationResult> UpdateAsync(PurchaseOrderDto dto, List<IFormFile> attachments)
        {
            try
            {
                // first check if he try to update approved PO
                var oldPurchaseOrder = await _unitOfWork.TableRepository<TbPurchaseOrder>().FindAsyncNoTracking(a => a.Id == dto.Id);

                if (oldPurchaseOrder.Status == PurchaseOrderStatus.Approved)
                    return OperationResult.FailureResult(NotifiAndAlertsResources.PurchaseOrder_CannotEditApprovedPO);

                var purchaseOrderEntity = _mapper.MapModel<PurchaseOrderDto, TbPurchaseOrder>(dto);

                // Transform Local → UTC 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                purchaseOrderEntity.IssueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.IssueDate, orgTimeZone);
                purchaseOrderEntity.DueDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.DueDate, orgTimeZone);

                var supplier = await _unitOfWork.TableRepository<TbSupplier>().FindByIdAsync(dto.SupplierId);
                if (supplier == null)
                    return OperationResult.FailureResult(ErpResources.SupplierNotFound);

                purchaseOrderEntity.SupplierName = supplier.Name; // Snapshot of supplier name
                purchaseOrderEntity.SupplierVATNumber = supplier.VATNumber; // Snapshot of supplier VAT number

                //  Calculate totals using reusable method
                await CalculateItemTotals(dto);

                var purchaseOrderResult = await _unitOfWork.TableRepository<TbPurchaseOrder>().UpdateAsync(purchaseOrderEntity);

                await SyncItems(purchaseOrderResult.Id, dto.Items);


                // prepare the dto for upload attachments
                var uploadAttachmentDto = new UploadAttachmentsDto
                {
                    ReferenceId = purchaseOrderResult.Id,
                    ReferenceType = AttachmentReferenceType.PurchaseOrder,
                    ExistingAttachments = dto.Attachments,
                    NewAttachments = attachments,
                    UploadPath = UploadFolders.PurchaseOrders.Attachments
                };


                var attachmentResult = await _attachmentService.UploadAttachmentsAsync(uploadAttachmentDto);
                if (!attachmentResult.Success)
                    return OperationResult.FailureResult(attachmentResult.Message);

                return OperationResult.SuccessResult(id: purchaseOrderResult.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while updating Purchase Order", ex);
                throw;
            }
        }

        #region Custom Methods
        public async Task<PurchaseOrderPreviewDto> GetPreviewAsync(Guid orderId)
        {
            // STEP 1: Get Order because the othe is depend on the order
            var order = await _unitOfWork.Repository<VwPurchaseOrderDetail>().FindAsyncNoTracking(a => a.Id == orderId);

            if (order == null)
                throw new NotFoundException("Purchase order not found.", _logger);

            var purchaseOrderDto = _mapper.MapModel<VwPurchaseOrderDetail, VwPurchaseOrderDetailDto>(order);

            //  Transform UTC → Local 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
            purchaseOrderDto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(purchaseOrderDto.IssueDate, orgTimeZone);
            purchaseOrderDto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(purchaseOrderDto.DueDate, orgTimeZone);


            // STEP 2: Items و Attachments 
            var items = await _unitOfWork.TableRepository<TbPurchaseOrderItem>().GetAsync(a => a.PurchaseOrderId == orderId && !a.IsDeleted);

            var attachments = await _unitOfWork.TableRepository<TbAttachment>().GetAsync(a => a.ReferenceId == orderId && !a.IsDeleted);

            return new PurchaseOrderPreviewDto
            {
                PurchaseOrder = purchaseOrderDto,
                Items = _mapper.MapList<TbPurchaseOrderItem, PurchaseOrderItemDto>(items).ToList(),
                Attachments = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList()
            };
        }
        #endregion


        #region Helper Methods
        private async Task SyncItems(Guid purchaseOrderId, List<PurchaseOrderItemDto> newItems)
        {
            try
            {
                var repo = _unitOfWork.TableRepository<TbPurchaseOrderItem>();

                // Get existing items
                var oldItems = (await repo.GetAsync(x => x.PurchaseOrderId == purchaseOrderId)).ToList();

                // Insert new items
                var newOnes = newItems.Where(x => x.Id == Guid.Empty).ToList();
                foreach (var item in newOnes)
                {
                    item.PurchaseOrderId = purchaseOrderId;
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

        private PurchaseOrderStatus DetermineStatus(SaveActionType submitAction)
        {
            return submitAction switch
            {
                SaveActionType.Draft => PurchaseOrderStatus.Draft,
                SaveActionType.Approve => PurchaseOrderStatus.Approved,
                _ => throw new ArgumentException("Invalid submit action.", nameof(submitAction))
            };
        }
        #endregion
    }
}
