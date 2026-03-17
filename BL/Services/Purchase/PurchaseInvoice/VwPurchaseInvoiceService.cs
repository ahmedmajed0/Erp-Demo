using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using DAL.Exceptions;
using Domains.Views.Purchase.PurchaseInvoice;
using Resources;
using Serilog;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.SearchDto;
using Shared.GeneralModels.PaginationModels;
using System.Linq.Expressions;

namespace BL.Services.Purchase.PurchaseInvoice
{
    public class VwPurchaseInvoiceService : IVwPurchaseInvoiceService
    {
        private readonly IPurchaseInvoiceItemService _purchaseInvoiceItemService;
        private readonly IAttachmentService _attachmentService;
        private readonly IRepository<VwPurchaseInvoice> _baseRepository;
        private readonly IRepository<VwPurchaseInvoiceDetail> _invoiceDetailsRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly ITimeZoneService _timeZoneService; //
        private readonly IRequestContextService _requestContext; // 

        public VwPurchaseInvoiceService(
            IPurchaseInvoiceItemService purchaseInvoiceItemService,
            IAttachmentService attachmentService,
            IRepository<VwPurchaseInvoice> baseRepository,
            IRepository<VwPurchaseInvoiceDetail> invoiceDetailsRepository,
            IBaseMapper mapper,
            ILogger logger,
            ITimeZoneService timeZoneService,
            IRequestContextService requestContext)
        {
            _purchaseInvoiceItemService = purchaseInvoiceItemService;
            _attachmentService = attachmentService;
            _baseRepository = baseRepository;
            _invoiceDetailsRepository = invoiceDetailsRepository;
            _mapper = mapper;
            _logger = logger;
            _timeZoneService = timeZoneService;
            _requestContext = requestContext;
        }

        public async Task<PaginatedDataModel<VwPurchaseInvoiceDto>> GetPageAsync(PurchaseSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);


            // Get Organization TimeZone 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

            var searchModel = criteriaModel as PurchaseSearchDto;

            Expression<Func<VwPurchaseInvoice, bool>> filter = x => x.IsDeleted == false;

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

            var result = await _baseRepository.GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.IssueDateUtc));

            var dtos = _mapper.MapList<VwPurchaseInvoice, VwPurchaseInvoiceDto>(result.Items);

            //  Transform UTC → Local 
            foreach (var dto in dtos)
            {
                dto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.IssueDate, orgTimeZone);
                dto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, orgTimeZone);
                dto.SupplyDate = TimeZoneInfo.ConvertTimeFromUtc(dto.SupplyDate, orgTimeZone);
            }

            return new PaginatedDataModel<VwPurchaseInvoiceDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }

        public async Task<PurchaseInvoiceFullDto> GetInvoiceDetailsAsync(Guid invoiceId)
        {
            var detailsDto = new PurchaseInvoiceFullDto();

            var purchaseInvoice = await _invoiceDetailsRepository.FindAsync(a => a.Id == invoiceId);

            if (purchaseInvoice == null)
                throw new NotFoundException("Purchase invoice not found.", _logger);

            detailsDto.Invoice = _mapper.MapModel<VwPurchaseInvoiceDetail, VwPurchaseInvoiceDetailDto>(purchaseInvoice);
            detailsDto.Items = await _purchaseInvoiceItemService.GetItemsByInvoiceIdAsync(invoiceId);
            detailsDto.Attachments = await _attachmentService.GetAttachmentsByReferenceIdAsync(invoiceId);

            return detailsDto;
        }

    }
}
