using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Reports.Operational.Purchase;
using Common.Enumerations.Reports.Operational;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using Domains.Procedures.Reports.Operational.Purchase;
using Domains.Procedures.Reports.Operational.Sales;
using Microsoft.Data.SqlClient;
using Serilog;
using Shared.DTOs.Reports.Operational.Purchase;
using Shared.DTOs.Reports.Operational.Sales;
using Shared.DTOs.Reports.Operational.SearchDtos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Reports.Operational.Purchase
{
    public class PurchaseReportService : IPurchaseReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITimeZoneService _timeZoneService;
        private readonly IRequestContextService _requestContext;
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;

        public PurchaseReportService(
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

        #region 1 Kpis
        public async Task<SpPurchaseDashboardKpiDto> GetKPIsAsync(PurchaseReportSearchDto searchDto)
        {
            try
            {
                var parameters = await BuildCommonParameters(searchDto);

                var entity = (await _unitOfWork.Repository<SpPurchaseDashboardKpi>()
                    .ExecuteStoredProcedureAsync(
                        storedProcedureName: "SpPurchaseDashboardKpis",
                        parameters: parameters.ToArray()
                    )).FirstOrDefault();

                var dto = _mapper.MapModel<SpPurchaseDashboardKpi, SpPurchaseDashboardKpiDto>(entity);

                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetKPIsAsync (Purchase)", ex);
                throw;
            }
        }
        #endregion

        #region 2 Trend

        public async Task<IEnumerable<SpPurchaseTrendChartDto>> GetPurcahseTrendAsync(PurchaseReportSearchDto searchDto)
        {
            try
            {
                var parameters = await BuildCommonParameters(searchDto);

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
                var entities = await _unitOfWork.Repository<SpPurchaseTrendChart>().ExecuteStoredProcedureAsync(
                    storedProcedureName: "SpPurchaseTrendCharts",
                    parameters: parameters.ToArray()
                );

                var dtos = _mapper.MapList<SpPurchaseTrendChart, SpPurchaseTrendChartDto>(entities);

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
                _logger.Error("Error in GetPurcahseTrendAsync", ex);
                throw;
            }
        }

        #endregion

        #region 3 Top Returned Products By Supplier
        public async Task<IEnumerable<SpTopReturnedProductsBySupplierDto>> GetTopReturnedProductsBySupplierAsync(PurchaseReportSearchDto searchDto)
        {
            try
            {
                var parameters = await BuildCommonParameters(searchDto);

                var entities = await _unitOfWork.Repository<SpTopReturnedProductsBySupplier>()
                    .ExecuteStoredProcedureAsync(
                        storedProcedureName: "SpTopReturnedProductsBySuppliers",
                        parameters: parameters.ToArray()
                    );

                var dtos = _mapper.MapList<SpTopReturnedProductsBySupplier, SpTopReturnedProductsBySupplierDto>(entities);

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetTopReturnedProductsBySupplierAsync", ex);
                throw;
            }
        }

        #endregion
        private async Task<List<SqlParameter>> BuildCommonParameters(PurchaseReportSearchDto searchDto)
        {
            var parameters = new List<SqlParameter>();

            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

            parameters.Add(new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier)
            {
                Value = _requestContext.OrganizationId
            });

            if (searchDto.StartDate.HasValue)
            {
                var startUtc = TimeZoneInfo.ConvertTimeToUtc(searchDto.StartDate.Value.Date, orgTimeZone);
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

            if (searchDto.SupplierId.HasValue)
                parameters.Add(new SqlParameter("@SupplierId", SqlDbType.UniqueIdentifier)
                {
                    Value = searchDto.SupplierId
                });

            return parameters;
        }

    }
}
