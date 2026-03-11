using BL.Contracts.IMapper;
using BL.Contracts.Services.Organization;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Organization;
using Resources;
using Serilog;
using Shared.DTOs.Organization;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Organization
{
    public class OrganizationAccountingSettingService : BaseService<TbOrganizationAccountingSetting, OrganizationAccountingSettingDto>, IOrganizationAccountingSettingService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITableRepository<TbOrganizationAccountingSetting> _baseRepository;


        public OrganizationAccountingSettingService(
            ILogger logger,
            IBaseMapper mapper,
            ITableRepository<TbOrganizationAccountingSetting> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
        }

        public async Task<OrganizationAccountingSettingDto> GetOrganizationAccountingSettingsAsync()
        {
            try
            {
                var entity = await _baseRepository.FindAsyncNoTracking(x =>  x.IsDeleted == false);
                if (entity == null)
                    throw new InvalidOperationException("Organization accounting settings not found.");
                return _mapper.MapModel<TbOrganizationAccountingSetting, OrganizationAccountingSettingDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in GetOrganizationAccountingSettingsAsync");
                throw;
            }
        }

        public new async Task<OperationResult> SaveAsync(OrganizationAccountingSettingDto dto)
        {
            try
            {
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto));

                // inside FindAsync function it will add the filter of organizationid automaticaly because of the IOrganizationScoped interface,
                // so we just need to check if there is any record exist or not, if not exist then we will create new one, if exist then we will update it
                var existingEntity = await _baseRepository.FindAsync(x => x.IsDeleted == false);
                if (existingEntity == null)
                    throw new InvalidOperationException("Organization accounting settings not found. Please configure accounting settings first.");

                // Update existing entity
                var entity = _mapper.MapModel<OrganizationAccountingSettingDto, TbOrganizationAccountingSetting>(dto);

                await _baseRepository.UpdateAsync(entity);
                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in SaveAsync");
                return OperationResult.FailureResult(ErpResources.SaveAccountingSettingsError);
            }
        }
    }
}
