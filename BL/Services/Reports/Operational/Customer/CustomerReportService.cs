using BL.Contracts.IMapper;
using BL.Contracts.Services.Reports.Operational.Customer;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Customer;
using Domains.Procedures.Reports.Operational.Customer;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Customer;
using Shared.DTOs.Reports.Operational.Customer;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Reports.Operational.Customer
{
    public class CustomerReportService : ICustomerReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRequestContextService _requestContext;

        public CustomerReportService(
            IBaseMapper mapper,
            ILogger logger,
            IRequestContextService requestContext,
            IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _logger = logger;
            _requestContext = requestContext;
            _unitOfWork = unitOfWork;
        }


        public async Task<PaginatedDataModel<SpCustomerBalanceReportDto>> GetPageAsync(BaseSearchCriteriaModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));
            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);
            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            var organizationId = _requestContext.OrganizationId;

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier)
                {
                    Value = organizationId
                },
                new SqlParameter("@SearchTerm", SqlDbType.NVarChar, 100)
                {
                    Value = !string.IsNullOrWhiteSpace(searchModel.SearchTerm)
                        ? searchModel.SearchTerm.Trim()
                        : DBNull.Value
                }
            };

            var result = await _unitOfWork.Repository<SpCustomerBalanceReport>().ExecuteStoredProcedureWithPaginationAsync(
                storedProcedureName: "SpCustomerBalanceReports",
                pageNumber: searchModel.PageNumber,
                pageSize: searchModel.PageSize,
                parameters: parameters.ToArray()
            );

            var dtos = _mapper.MapList<SpCustomerBalanceReport, SpCustomerBalanceReportDto>(result.Items);

            return new PaginatedDataModel<SpCustomerBalanceReportDto>(
                dtos,
                result.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize
            );
        }

        public async Task<SpCustomerBalanceReportKpiDto?> GetKPIsAsync()
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier)
                {
                    Value = _requestContext.OrganizationId
                }
            };

            var result = await _unitOfWork.Repository<SpCustomerBalanceReportKpi>().ExecuteStoredProcedureAsync(
                storedProcedureName: "SpCustomerBalanceReportKpis",
                parameters: parameters.ToArray()
            );

            var summary = result.FirstOrDefault();
            if (summary == null) return null;

            return _mapper.MapModel<SpCustomerBalanceReportKpi, SpCustomerBalanceReportKpiDto>(summary);
        }
    }
}
