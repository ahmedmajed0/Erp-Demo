using BL.Contracts.IMapper;
using BL.Contracts.Services.Customer;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using Domains.Procedures.Customer;
using Microsoft.Data.SqlClient;
using Serilog;
using Shared.DTOs.Customer;
using System.Data;

namespace BL.Services.Customer
{
    public class SpGetCustomerFinancialSummaryService : ISpGetCustomerFinancialSummaryService
    {
        private readonly IRepository<SpGetCustomerFinancialSummary> _baseRepository;
        private readonly IRequestContextService _requestContextService;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        public SpGetCustomerFinancialSummaryService(IRepository<SpGetCustomerFinancialSummary> baseRepository, IRequestContextService requestContextService, IBaseMapper mapper, ILogger logger)
        {
            _baseRepository = baseRepository;
            _requestContextService = requestContextService;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<SpGetCustomerFinancialSummaryDto> FindByCustomerIdAsync(Guid customerId)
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
                var entity = (await _baseRepository.ExecuteStoredProcedureAsync(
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
