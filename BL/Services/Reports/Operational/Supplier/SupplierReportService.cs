using BL.Contracts.IMapper;
using BL.Contracts.Services.Reports.Operational.Supplier;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using Domains.Procedures.Reports.Operational.Supplier;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Reports.Operational.Supplier;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Reports.Operational.Supplier
{
    public class SupplierReportService : ISupplierReportService
    {
        private readonly IRepository<SpSupplierBalanceReport> _reportRepository;
        private readonly IRepository<SpSupplierBalanceReportKpi> _kpiRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRequestContextService _requestContext;

        public SupplierReportService(
            IRepository<SpSupplierBalanceReport> reportRepository,
            IRepository<SpSupplierBalanceReportKpi> kpiRepository,
            IBaseMapper mapper,
            ILogger logger,
            IRequestContextService requestContext)
        {
            _reportRepository = reportRepository;
            _kpiRepository = kpiRepository;
            _mapper = mapper;
            _logger = logger;
            _requestContext = requestContext;
        }

        public async Task<PaginatedDataModel<SpSupplierBalanceReportDto>> GetPageAsync(BaseSearchCriteriaModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));
            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);
            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier)
                {
                    Value = _requestContext.OrganizationId
                },
                new SqlParameter("@SearchTerm", SqlDbType.NVarChar, 100)
                {
                    Value = !string.IsNullOrWhiteSpace(searchModel.SearchTerm)
                        ? searchModel.SearchTerm.Trim()
                        : DBNull.Value
                }
            };

            var result = await _reportRepository.ExecuteStoredProcedureWithPaginationAsync(
                storedProcedureName: "SpSupplierBalanceReports",
                pageNumber: searchModel.PageNumber,
                pageSize: searchModel.PageSize,
                parameters: parameters.ToArray()
            );

            var dtos = _mapper.MapList<SpSupplierBalanceReport, SpSupplierBalanceReportDto>(result.Items);

            return new PaginatedDataModel<SpSupplierBalanceReportDto>(
                dtos,
                result.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize
            );
        }

        public async Task<SpSupplierBalanceReportKpiDto?> GetKpisAsync()
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier)
                {
                    Value = _requestContext.OrganizationId
                }
            };

            var result = await _kpiRepository.ExecuteStoredProcedureAsync(
                storedProcedureName: "SpSupplierBalanceReportKpis",
                parameters: parameters.ToArray()
            );

            var kpi = result.FirstOrDefault();
            if (kpi == null) return null;

            return _mapper.MapModel<SpSupplierBalanceReportKpi, SpSupplierBalanceReportKpiDto>(kpi);
        }
    }
}

