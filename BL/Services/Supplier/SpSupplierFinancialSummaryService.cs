using BL.Contracts.IMapper;
using BL.Contracts.Services.Supplier;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using Domains.Procedures.Customer;
using Domains.Procedures.Supplier;
using Microsoft.Data.SqlClient;
using Serilog;
using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Supplier
{
    public class SpSupplierFinancialSummaryService : ISpSupplierFinancialSummaryService
    {
        private readonly IRepository<SpSupplierFinancialSummary> _baseRepository;
        private readonly IRequestContextService _requestContextService;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        public SpSupplierFinancialSummaryService(IRepository<SpSupplierFinancialSummary> baseRepository,
            IRequestContextService requestContextService,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _requestContextService = requestContextService;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<SpSupplierFinancialSummaryDto> FindBySupplierIdAsync(Guid supplierId)
        {
            try
            {
                // Build parameters list
                var parameters = new List<SqlParameter>
            {
                new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier) { Value = _requestContextService.OrganizationId },
                new SqlParameter("@SupplierId ", SqlDbType.UniqueIdentifier) { Value = supplierId }
            };

                // Execute stored procedure
                var entity = (await _baseRepository.ExecuteStoredProcedureAsync(
                    storedProcedureName: "SpSupplierFinancialSummary",
                    parameters: parameters.ToArray()
                )).FirstOrDefault();

                var dto = _mapper.MapModel<SpSupplierFinancialSummary, SpSupplierFinancialSummaryDto>(entity);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in FindByCustomerIdAsync for SupplierId: ", supplierId);
                throw new ApplicationException("An error occurred while retrieving supplier financial summary.", ex);
            }

        }
    }
}
