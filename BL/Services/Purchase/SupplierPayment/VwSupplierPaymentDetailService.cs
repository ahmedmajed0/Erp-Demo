using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Purchase.SupplierPayment;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using Domains.Views.Purchase.SupplierPayment;
using Serilog;
using Shared.DTOs.Purchase.SupplierPayments;

namespace BL.Services.Purchase.SupplierPayment
{
    public class VwSupplierPaymentDetailService : IVwSupplierPaymentDetailService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITimeZoneService _timeZoneService;
        private readonly IRequestContextService _requestContext;
        private readonly IRepository<VwSupplierPaymentDetail> _baseRepository;

        public VwSupplierPaymentDetailService(
            ILogger logger,
            IBaseMapper mapper,
            IRepository<VwSupplierPaymentDetail> baseRepository,
            IRequestContextService requestContext,
            ITimeZoneService timeZoneService)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
            _requestContext = requestContext;
            _timeZoneService = timeZoneService;
        }
        public async Task<IEnumerable<VwSupplierPaymentDetailDto>> GetByPaymentIdAsync(Guid paymentId)
        {
            try
            {
                var entities = await _baseRepository.GetAsync(a => a.Id == paymentId && a.IsDeleted == false);
                var dtos = _mapper.MapList<VwSupplierPaymentDetail, VwSupplierPaymentDetailDto>(entities);

                // Get Organization TimeZone 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                //  Transform UTC → Local 
                foreach (var dto in dtos)
                {
                    dto.PaymentDate = TimeZoneInfo.ConvertTimeFromUtc(dto.PaymentDate, orgTimeZone);
                    dto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, orgTimeZone);
                }

                return dtos;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<VwSupplierPaymentDetailDto>> GetByPurchaseInvoiceIdAsync(Guid purchaseInvoiceId)
        {
            try
            {
                var entities = await _baseRepository.GetAsync(a => a.PurchaseInvoiceId == purchaseInvoiceId && a.IsDeleted == false);
                var dtos = _mapper.MapList<VwSupplierPaymentDetail, VwSupplierPaymentDetailDto>(entities);

                // Get Organization TimeZone 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                //  Transform UTC → Local 
                foreach (var dto in dtos)
                {
                    dto.PaymentDate = TimeZoneInfo.ConvertTimeFromUtc(dto.PaymentDate, orgTimeZone);
                    dto.DueDate = TimeZoneInfo.ConvertTimeFromUtc(dto.DueDate, orgTimeZone);
                }

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error in GetByPurchaseInvoiceIdAsync: {purchaseInvoiceId}");
                throw;
            }
        }
    }
}
