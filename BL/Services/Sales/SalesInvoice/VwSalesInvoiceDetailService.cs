using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Sales.SalesInvoice;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using Domains.Views.Sales.SalesInvoice;
using Serilog;
using Shared.DTOs.Sales.SalesInvoice;

namespace BL.Services.Sales.SalesInvoice
{
    public class VwSalesInvoiceDetailService : IVwSalesInvoiceDetailService
    {
        private readonly ITimeZoneService _timeZoneService; //
        private readonly IRequestContextService _requestContext; // 
        private readonly IRepository<VwSalesInvoiceDetail> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwSalesInvoiceDetailService(
            IPurchaseInvoiceItemService purchaseInvoiceItemService,
            IAttachmentService attachmentService,
            IRepository<VwSalesInvoiceDetail> baseRepository,
            ITimeZoneService timeZoneService, // 
            IRequestContextService requestContext,
            IBaseMapper mapper,
            ILogger logger)
        {
            _timeZoneService = timeZoneService; // 
            _requestContext = requestContext; // 
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<VwSalesInvoiceDetailDto> FindBySalesInvoiceIdAsync(Guid salesInvoiceId)
        {
            try
            {
                var invoiceDetails = await _baseRepository.FindAsyncNoTracking(a => a.Id == salesInvoiceId);

                var dto = _mapper.MapModel<VwSalesInvoiceDetail, VwSalesInvoiceDetailDto>(invoiceDetails);

                // UTC → Local
                var tz = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);
                dto.IssueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.IssueDate, tz);
                dto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, tz);
                dto.SupplyDate = TimeZoneInfo.ConvertTimeFromUtc(dto.SupplyDate, tz);

                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while getting FindBySalesInvoiceIdAsync by SalesInvoiceId {salesInvoiceId}");
                throw;
            }
        }
    }
}
