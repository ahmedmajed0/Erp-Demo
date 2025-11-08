using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Settings;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Category;
using Domains.Entities.Settings;
using Serilog;
using Shared.DTOs.Category;
using Shared.DTOs.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Settings
{
    public class SettingService : BaseService<TbSetting, SettingDto>, ISettingService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITableRepository<TbSetting> _baseRepository;


        public SettingService(
            ILogger logger,
            IBaseMapper mapper,
            ITableRepository<TbSetting> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
        }

        public async Task<SettingDto> GetSystemSettings()
        {
           var settingEntity = (await _baseRepository.GetAllAsync()).FirstOrDefault();
            if (settingEntity == null)
            {
                _logger.Warning("System settings not found.");
                throw new Exception("System settings not found.");
            }
            var settingDto = _mapper.MapModel<TbSetting, SettingDto>(settingEntity);
            return settingDto;
        }
    }
}
