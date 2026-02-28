using BL.Contracts.IMapper;
using BL.Contracts.Services.Reports.Operational.Stock;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using Domains.Procedures.Reports.Operational.Stock;
using Domains.Views.Product;
using Domains.Views.Reports.Operational.Stock;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Product.SearchDto;
using Shared.DTOs.Reports.Operational.Stock;
using Shared.GeneralModels.PaginationModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Reports.Operational.Stock
{
    public class StockReportService : IStockReportService
    {
        private readonly IRepository<VwStockReportKPI> _kpisRepository;
        private readonly IRepository<SpStockReport> _stockReportRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRequestContextService _requestContext;

        public StockReportService(
            IRepository<VwStockReportKPI> kpisRepository,
            IRepository<SpStockReport> stockReportRepository,
            IBaseMapper mapper,
            ILogger logger,
            IRequestContextService requestContext)
        {
            _kpisRepository = kpisRepository;
            _stockReportRepository = stockReportRepository;
            _mapper = mapper;
            _logger = logger;
            _requestContext = requestContext;
        }

        public async Task<PaginatedDataModel<SpStockReportDto>> GetPageAsync(ProductSearchDto searchModel)
        {
            // Validation
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));
            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);
            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Get OrganizationId from current context
            var organizationId = _requestContext.OrganizationId;

            // Build parameters list
            // Build parameters list
            var parameters = new List<SqlParameter>
            {
                // Required: OrganizationId
                new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier)
                {
                    Value = organizationId
                },
        
                // Optional: Product Name
                new SqlParameter("@ProductName", SqlDbType.NVarChar, 255)
                {
                    Value = string.IsNullOrWhiteSpace(searchModel.ProductName)
                        ? DBNull.Value
                        : searchModel.ProductName.Trim()
                },
        
                // Optional: Barcode
                new SqlParameter("@Barcode", SqlDbType.NVarChar, 255)
                {
                    Value = string.IsNullOrWhiteSpace(searchModel.Barcode)
                        ? DBNull.Value
                        : searchModel.Barcode.Trim()
                },
        
                // Optional: LowStockOnly
                new SqlParameter("@LowStockOnly", SqlDbType.Bit)
                {
                    Value = searchModel.LowStockOnly
                }
            };



            // Execute stored procedure with pagination
            var products = await _stockReportRepository.ExecuteStoredProcedureWithPaginationAsync(
                storedProcedureName: "SpStockReport",
                pageNumber: searchModel.PageNumber,
                pageSize: searchModel.PageSize,
                parameters: parameters.ToArray()
            );

            // Map to DTOs (if needed - depends on your SP return type)
            var productsDtos = _mapper.MapList<SpStockReport, SpStockReportDto>(products.Items);

            return new PaginatedDataModel<SpStockReportDto>(
                productsDtos,
                products.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize
            );
        }


        public async Task<VwStockReportKPIDto> GetKPIs()
        {
            var entity = (await _kpisRepository.GetAllAsync()).FirstOrDefault();
            return _mapper.MapModel<VwStockReportKPI, VwStockReportKPIDto>(entity);
        }

    }
}
