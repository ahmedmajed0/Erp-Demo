using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Purchase.SupplierPayment;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using Domains.Views.Purchase.SupplierPayment;
using Resources;
using Serilog;
using Shared.DTOs.Purchase.Search;
using Shared.DTOs.Purchase.SupplierPayments;
using Shared.GeneralModels.PaginationModels;
using System.Linq.Expressions;

namespace BL.Services.Purchase.SupplierPayment
{
    public class VwSupplierPaymentService : IVwSupplierPaymentService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITimeZoneService _timeZoneService;
        private readonly IRequestContextService _requestContext;
        private readonly IRepository<VwSupplierPayment> _baseRepository;

        public VwSupplierPaymentService(
            ILogger logger,
            IBaseMapper mapper,
            ITimeZoneService timeZoneService,
            IRequestContextService requestContext,
            IRepository<VwSupplierPayment> baseRepository)
        {
            _mapper = mapper;
            _logger = logger;
            _baseRepository = baseRepository;
            _requestContext = requestContext;
            _timeZoneService = timeZoneService;
        }

        public async Task<PaginatedDataModel<VwSupplierPaymentDto>> GetPageAsync(SupplierPaymentSearchDto searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Get Organization TimeZone 
            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

            // Base filter for active entities
            Expression<Func<VwSupplierPayment, bool>> filter = x => x.IsDeleted == false;

            // Search specifically in ProductName field

            // Other filters

            if (searchModel.SupplierId.HasValue)
            {
                filter = filter.And(x => x.SupplierId == searchModel.SupplierId.Value);
            }

            if (searchModel.AccountId.HasValue)
            {
                filter = filter.And(x => x.AccountId == searchModel.AccountId.Value);
            }


            //if (searchModel.Type != null)
            //{
            //    filter = filter.And(x => x.Type == searchModel.Type);
            //}

            if (searchModel.MinAmount.HasValue)
            {
                filter = filter.And(x => x.TotalAmount >= searchModel.MinAmount);
            }
            if (searchModel.MaxAmount.HasValue)
            {
                filter = filter.And(x => x.TotalAmount <= searchModel.MaxAmount);
            }



            if (searchModel.StartDate.HasValue)
            {
                var startUtc = TimeZoneInfo.ConvertTimeToUtc(searchModel.StartDate.Value.Date, orgTimeZone);
                filter = filter.And(x => x.PaymentDateUtc >= startUtc);
            }

            if (searchModel.EndDate.HasValue)
            {
                var endUtc = TimeZoneInfo.ConvertTimeToUtc(searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1), orgTimeZone);
                filter = filter.And(x => x.PaymentDateUtc <= endUtc);
            }


            var transactions = await _baseRepository.GetPageAsync(
                searchModel.PageNumber,
                searchModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.PaymentDateUtc).ThenByDescending(x => x.ReferenceCode));

            var dtos = _mapper.MapList<VwSupplierPayment, VwSupplierPaymentDto>(transactions.Items);

            //  Transform UTC → Local 
            foreach (var dto in dtos)
            {
                dto.PaymentDate = TimeZoneInfo.ConvertTimeFromUtc(dto.PaymentDate, orgTimeZone);
            }

            return new PaginatedDataModel<VwSupplierPaymentDto>(
                dtos,
                transactions.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize);
        }
    }
}
