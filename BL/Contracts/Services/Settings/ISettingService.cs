using BL.Contracts.Services.Base;
using Domains.Entities.Category;
using Domains.Entities.Settings;
using Shared.DTOs.Category;
using Shared.DTOs.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Settings
{
    public interface ISettingService : IBaseService<TbSetting, SettingDto>
    {
        Task<SettingDto> GetSystemSettings();
    }
}
