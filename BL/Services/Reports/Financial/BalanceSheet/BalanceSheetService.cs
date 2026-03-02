using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Reports.Financial.BalanceSheet;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using Domains.Procedures.Reports.Financial.BalanceSheet;
using Microsoft.Data.SqlClient;
using Serilog;
using Shared.DTOs.Reports.Financial.BalanceSheet;
using Shared.DTOs.Reports.Financial.SearchDtos;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Reports.Financial.BalanceSheet
{
    public class BalanceSheetService : IBalanceSheetService
    {
        private readonly IRepository<SpBalanceSheet> _reportRepository;
        private readonly ITimeZoneService _timeZoneService;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRequestContextService _requestContext;

        public BalanceSheetService(
            IRepository<SpBalanceSheet> reportRepository,
            IBaseMapper mapper,
            ILogger logger,
            IRequestContextService requestContext,
            ITimeZoneService timeZoneService)
        {
            _reportRepository = reportRepository;
            _mapper = mapper;
            _logger = logger;
            _requestContext = requestContext;
            _timeZoneService = timeZoneService;
        }

        public async Task<IEnumerable<SpBalanceSheetDto>> GetBalanceSheetAsync(BalanceSheetSearchDto searchDto)
        {
            var parameters = new List<SqlParameter>
        {
            new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier)
            {
                Value = _requestContext.OrganizationId
            }
        };

            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

            if (searchDto.AsOfDate.HasValue)
            {
                var asOfUtc = TimeZoneInfo.ConvertTimeToUtc(
                    searchDto.AsOfDate.Value.Date.AddDays(1).AddTicks(-1),
                    orgTimeZone);

                parameters.Add(new SqlParameter("@AsOfDateUtc", SqlDbType.DateTime)
                {
                    Value = asOfUtc
                });
            }

            var result = await _reportRepository.ExecuteStoredProcedureAsync(
                storedProcedureName: "SpBalanceSheets",
                parameters: parameters.ToArray()
            );

            return _mapper.MapList<SpBalanceSheet, SpBalanceSheetDto>(result);
        }
    }
}
