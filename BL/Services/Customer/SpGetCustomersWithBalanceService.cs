using BL.Contracts.IMapper;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Supplier;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Procedures.Customer;
using Domains.Procedures.Supplier;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;
using Shared.DTOs.Customer.SearchDto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Customer
{
    public class SpGetCustomersWithBalanceService : ISpGetCustomersWithBalanceService
    {
        private readonly IRepository<SpGetCustomersWithBalance> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public SpGetCustomersWithBalanceService(
            IRepository<SpGetCustomersWithBalance> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedDataModel<SpGetCustomersWithBalanceDto>> GetPageAsync(CustomerSearchDto criteriaModel, Guid organizationId)
        {
            try
            {
                if (criteriaModel == null)
                    throw new ArgumentNullException(nameof(criteriaModel));

                if (criteriaModel.PageNumber < 1)
                    throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

                if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                    throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

                // Build parameters list
                var parameters = new List<SqlParameter>();

                // Get Active Records Only
                parameters.Add(new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier)
                {
                    Value = organizationId
                });

                parameters.Add(new SqlParameter("@IsDeleted", SqlDbType.Bit)
                {
                    Value = false
                });

                // Search Term
                parameters.Add(new SqlParameter("@SearchTerm", SqlDbType.NVarChar, 255)
                {
                    Value = string.IsNullOrWhiteSpace(criteriaModel.SearchTerm)
                        ? DBNull.Value
                        : criteriaModel.SearchTerm.Trim()
                });

                parameters.Add(new SqlParameter("@OverdueOnly", SqlDbType.Bit)
                {
                    Value = criteriaModel.OverdueOnly.HasValue
                        ? criteriaModel.OverdueOnly.Value
                        : (object)DBNull.Value
                });


                // Execute stored procedure with pagination
                var entitiesList = await _baseRepository.ExecuteStoredProcedureWithPaginationAsync(
                    storedProcedureName: "SpGetCustomersWithBalances",
                    pageNumber: criteriaModel.PageNumber,
                    pageSize: criteriaModel.PageSize,
                    parameters: parameters.ToArray()
                );

                // Map to DTOs
                var dtoList = _mapper.MapList<SpGetCustomersWithBalance, SpGetCustomersWithBalanceDto>(entitiesList.Items.OrderBy(a => a.CreatedDateUtc));

                return new PaginatedDataModel<SpGetCustomersWithBalanceDto>(dtoList, entitiesList.TotalRecords, entitiesList.PageNumber, entitiesList.PageSize);
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetPageAsync for supplier with balances", ex);
                throw;
            }

        }
    }
}
