using BL.Contracts.IMapper;
using BL.Contracts.Services.Customer;
using BL.Extensions;
using DAL.Contracts.Repositories;
using Domains.Views.Customer;
using Resources;
using Serilog;
using Shared.DTOs.Customer;
using Shared.DTOs.Customer.SearchDto;
using Shared.GeneralModels.PaginationModels;
using System.Linq.Expressions;

namespace BL.Services.Customer
{

    public class VwCustomersWithBalanceService : IVwCustomersWithBalanceService
    {

        private readonly IRepository<VwCustomersWithBalance> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwCustomersWithBalanceService(
            IRepository<VwCustomersWithBalance> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedDataModel<VwCustomersWithBalanceDto>> GetPageAsync(CustomerSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            var searchModel = criteriaModel as CustomerSearchDto;

            Expression<Func<VwCustomersWithBalance, bool>> filter = x => x.IsDeleted == false;

            if (searchModel != null)
            {
                if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
                {
                    var term = searchModel.SearchTerm.Trim().ToLower();
                    filter = filter.And(x =>
                        (x.Name != null && x.Name.ToLower().Contains(term)));
                }
            }

            var result = await _baseRepository.GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.CreatedDateUtc));

            var dtos = _mapper.MapList<VwCustomersWithBalance, VwCustomersWithBalanceDto>(result.Items);

            return new PaginatedDataModel<VwCustomersWithBalanceDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }

        public async Task<VwCustomersWithBalanceDto> FindByCustomerIdAsync(Guid customerId)
        {
            if (customerId == Guid.Empty)
                throw new ArgumentException("Invalid CustomerId", nameof(customerId));

            var entity = await _baseRepository.FindAsync(x => x.Id == customerId && x.IsDeleted == false);
            if (entity == null)
            {
                throw new KeyNotFoundException("Customer Not Found");
            }
            var dto = _mapper.MapModel<VwCustomersWithBalance, VwCustomersWithBalanceDto>(entity);
            return dto;
        }
    }
}
