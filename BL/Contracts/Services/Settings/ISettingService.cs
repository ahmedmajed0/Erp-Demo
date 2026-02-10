using BL.Contracts.Services.Base;
using Domains.Entities.Settings;
using Shared.DTOs.Settings;

namespace BL.Contracts.Services.Settings
{
    public interface ISettingService : IBaseService<TbSetting, SettingDto>
    {
        Task<SettingDto> GetSystemSettings();
    }
}
