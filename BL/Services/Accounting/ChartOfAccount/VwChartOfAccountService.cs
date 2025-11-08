using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Services.Base;
using Common.Enumerations.Accounting;
using DAL.Contracts.Repositories;
using Domains.Entities.Accounting;
using Domains.Views.Accounting;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.ChartOfAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Accounting.ChartOfAccount
{
    public class VwChartOfAccountService :   IVwChartOfAccountService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IRepository<VwChartOfAccount> _baseRepository;


        public VwChartOfAccountService(
            ILogger logger,
            IBaseMapper mapper,
            IRepository<VwChartOfAccount> baseRepository)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
        }

        public async Task<IEnumerable<VwChartOfAccountDto>> GetAllAsync(Guid organizationId)
        {
            // Validate input
            if (organizationId == Guid.Empty) throw new ArgumentException(ErpResources.OrganizationNotFound, nameof(organizationId));
            try
            {
                var entities = (await _baseRepository.GetAsync(x => x.OrganizationId == organizationId && x.AccountStatus == AccountStatus.Active)).OrderBy(a => a.CreatedDateUtc).ToList();
                var dtos = _mapper.MapList<VwChartOfAccount, VwChartOfAccountDto>(entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ChartOfAccounts);
                throw new Exception(string.Format(ValidationResources.GetEntitiesError, ErpResources.ChartOfAccounts), ex);
            }
        }
    }
}
