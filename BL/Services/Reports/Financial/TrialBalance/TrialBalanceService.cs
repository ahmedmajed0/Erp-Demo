using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Reports.Financial.TrialBalance;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using Domains.Procedures.Reports.Financial.TrialBalance;
using Microsoft.Data.SqlClient;
using Serilog;
using Shared.DTOs.Reports.Financial.SearchDtos;
using Shared.DTOs.Reports.Financial.TrialBalance;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Reports.Financial.TrialBalance
{
    public class TrialBalanceService : ITrialBalanceService
    {
        private readonly IRepository<SpTrialBalance> _reportRepository;
        private readonly ITimeZoneService _timeZoneService;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRequestContextService _requestContext;

        public TrialBalanceService(
            IRepository<SpTrialBalance> reportRepository,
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

        public async Task<IEnumerable<SpTrialBalanceDto>> GetTrialBalanceAsync(TrialBalanceSearchDto searchDto)
        {
            var parameters = new List<SqlParameter>
        {
            new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier)
            {
                Value = _requestContext.OrganizationId
            }
        };

            var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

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

            var result = await _reportRepository.ExecuteStoredProcedureAsync(
                storedProcedureName: "SpTrialBalances",
                parameters: parameters.ToArray()
            );

            return _mapper.MapList<SpTrialBalance, SpTrialBalanceDto>(result);
        }
    }
}
