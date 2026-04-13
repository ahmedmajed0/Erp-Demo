using BL.Contracts.IMapper;
using BL.Contracts.Services.Sales.Customer;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using Domains.Procedures.Customer;
using Domains.Views.Sales.Customer;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Sales.Customer;
using Shared.DTOs.Sales.Search;
using Shared.GeneralModels.PaginationModels;
using System.Data;
using System.Linq.Expressions;

namespace BL.Services.Sales.Customer
{

    public class CustomerBalanceQueryService : ICustomerBalanceQueryService
    {

        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestContextService _requestContextService;

        public CustomerBalanceQueryService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IRequestContextService requestContextService)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _requestContextService = requestContextService;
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
                        x.Name != null && x.Name.ToLower().Contains(term));
                }
            }

            var result = await _unitOfWork.Repository<VwCustomersWithBalance>().GetPageAsync(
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

        public async Task<VwCustomersWithBalanceDto> GetCustomerWithBalanceByIdAsync(Guid customerId)
        {
            if (customerId == Guid.Empty)
                throw new ArgumentException("Invalid CustomerId", nameof(customerId));

            var entity = await _unitOfWork.Repository<VwCustomersWithBalance>().FindAsync(x => x.Id == customerId && x.IsDeleted == false);
            if (entity == null)
            {
                throw new KeyNotFoundException("Customer Not Found");
            }
            var dto = _mapper.MapModel<VwCustomersWithBalance, VwCustomersWithBalanceDto>(entity);
            return dto;
        }

        public async Task<SpGetCustomerFinancialSummaryDto> GetFinancialSummaryAsync(Guid customerId)
        {
            try
            {
                // Build parameters list
                var parameters = new List<SqlParameter>
            {
                new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier) { Value = _requestContextService.OrganizationId },
                new SqlParameter("@CustomerId", SqlDbType.UniqueIdentifier) { Value = customerId }
            };

                // Execute stored procedure
                var entity = (await _unitOfWork.Repository<SpGetCustomerFinancialSummary>().ExecuteStoredProcedureAsync(
                    storedProcedureName: "SpGetCustomerFinancialSummary",
                    parameters: parameters.ToArray()
                )).FirstOrDefault();

                var dto = _mapper.MapModel<SpGetCustomerFinancialSummary, SpGetCustomerFinancialSummaryDto>(entity);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in FindByCustomerIdAsync for CustomerId: ", customerId);
                throw new ApplicationException("An error occurred while retrieving customer financial summary.", ex);
            }
        }
    }
}
