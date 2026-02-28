using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Reports.Operational.Sales;
using Common.Enumerations.Reports.Operational;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Domains.Procedures.Reports.Operational.Sales;
using Domains.Views.Sales.SalesInvoice;
using Microsoft.Data.SqlClient;
using Serilog;
using Shared.DTOs.Reports.Operational.Sales;
using Shared.DTOs.Reports.Operational.SearchDtos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Reports.Operational.Sales
{
    public class SalesReportService : ISalesReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITimeZoneService _timeZoneService;
        private readonly IRequestContextService _requestContext;
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;

        public SalesReportService(
            IUnitOfWork unitOfWork,
            ITimeZoneService timeZoneService,
            IRequestContextService requestContext,
            ILogger logger,
            IBaseMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _timeZoneService = timeZoneService;
            _requestContext = requestContext;
            _logger = logger;
            _mapper = mapper;
        }

        #region 1️⃣ KPIs

        public async Task<SpSalesDashboardKpiDto> GetKPIsAsync(SalesReportSearchDto searchDto)
        {
            try
            {
                var parameters = await BuildCommonParameters(searchDto, includeCustomer: true);

                var entity = (await _unitOfWork.Repository<SpSalesDashboardKpi>().ExecuteStoredProcedureAsync(
                    storedProcedureName: "SpSalesDashboardKpis",
                    parameters: parameters.ToArray()
                )).FirstOrDefault();

                var dto = _mapper.MapModel<SpSalesDashboardKpi, SpSalesDashboardKpiDto>(entity);

                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetKPIsAsync", ex);
                throw;
            }
        }

        #endregion

        #region 2️⃣ Trend

        public async Task<IEnumerable<SpSalesTrendChartDto>> GetSalesTrendAsync(SalesReportSearchDto searchDto)
        {
            try
            {
                var parameters = await BuildCommonParameters(searchDto, includeCustomer: true);

                if (searchDto.StartDate.HasValue && searchDto.EndDate.HasValue)
                {
                    var days = (searchDto.EndDate.Value - searchDto.StartDate.Value).Days;

                    TrendGroupBy groupBy = TrendGroupBy.Daily;
                    if (days <= 31)
                        groupBy = TrendGroupBy.Daily;
                    else if (days <= 90)
                        groupBy = TrendGroupBy.Weekly;
                    else if (days <= 365)
                        groupBy = TrendGroupBy.Monthly;
                    else
                        groupBy = TrendGroupBy.Yearly;  //  أكتر من سنتين


                    parameters.Add(new SqlParameter("@GroupBy", SqlDbType.Int)
                    {
                        Value = (int)groupBy
                    });
                }


                // Execute stored procedure
                var entities = await _unitOfWork.Repository<SpSalesTrendChart>().ExecuteStoredProcedureAsync(
                    storedProcedureName: "SpSalesTrendCharts",
                    parameters: parameters.ToArray()
                );

                var dtos = _mapper.MapList<SpSalesTrendChart, SpSalesTrendChartDto>(entities);

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                //  Transform UTC → Local 
                foreach (var dto in dtos)
                {
                    dto.DateKey = TimeZoneInfo.ConvertTimeFromUtc(dto.DateKey, orgTimeZone);
                }

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetSalesTrendAsync", ex);
                throw;
            }
        }

        #endregion

        #region 3️⃣ Top Customers

        public async Task<IEnumerable<SpTopBuyingCustomerDto>> GetTopBuyingCustomersAsync(SalesReportSearchDto searchDto)
        {
            try
            {
                var parameters = await BuildCommonParameters(searchDto, includeCustomer: false);

                parameters.Add(new SqlParameter("@TopN", SqlDbType.Int)
                {
                    Value = 10
                });

                var entities = await _unitOfWork.Repository<SpTopBuyingCustomer>().ExecuteStoredProcedureAsync(
                    storedProcedureName: "SpTopBuyingCustomers",
                    parameters: parameters.ToArray()
                );

                var dtos = _mapper.MapList<SpTopBuyingCustomer, SpTopBuyingCustomerDto>(entities);

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetTopBuyingCustomersAsync", ex);
                throw;
            }
        }

        #endregion

        #region 4️⃣ Top Products

        public async Task<IEnumerable<SpTopSellingProductDto>> GetTopSellingProductsAsync(SalesReportSearchDto searchDto)
        {
            try
            {
                var parameters = await BuildCommonParameters(searchDto, includeCustomer: false);

                parameters.Add(new SqlParameter("@TopCount", SqlDbType.Int)
                {
                    Value = 10
                });

                var entities = await _unitOfWork.Repository<SpTopSellingProduct>().ExecuteStoredProcedureAsync(
                    storedProcedureName: "SpTopSellingProducts",
                    parameters: parameters.ToArray()
                );

                var dtos = _mapper.MapList<SpTopSellingProduct, SpTopSellingProductDto>(entities);

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetTopSellingProductsAsync", ex);
                throw;
            }
        }

        #endregion


        #region 🔹 Shared Parameter Builder

        private async Task<List<SqlParameter>> BuildCommonParameters(
            SalesReportSearchDto searchDto,
            bool includeCustomer)
        {
            var parameters = new List<SqlParameter>();

            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

            parameters.Add(new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier)
            {
                Value = _requestContext.OrganizationId
            });

            if (searchDto.StartDate.HasValue)
            {
                var startUtc = TimeZoneInfo.ConvertTimeToUtc(
                    searchDto.StartDate.Value.Date,
                    orgTimeZone);

                parameters.Add(new SqlParameter("@StartDateUtc", SqlDbType.DateTime)
                {
                    Value = startUtc
                });
            }

            if (searchDto.EndDate.HasValue)
            {
                var endUtc = TimeZoneInfo.ConvertTimeToUtc(
                    searchDto.EndDate.Value.Date.AddDays(1).AddTicks(-1),
                    orgTimeZone);

                parameters.Add(new SqlParameter("@EndDateUtc", SqlDbType.DateTime)
                {
                    Value = endUtc
                });
            }

            if (searchDto.WarehouseId.HasValue)
                parameters.Add(new SqlParameter("@WarehouseId", SqlDbType.UniqueIdentifier)
                {
                    Value = searchDto.WarehouseId
                });

            if (includeCustomer && searchDto.CustomerId.HasValue)
                parameters.Add(new SqlParameter("@CustomerId", SqlDbType.UniqueIdentifier)
                {
                    Value = searchDto.CustomerId
                });

            return parameters;
        }

        #endregion
    }
}
