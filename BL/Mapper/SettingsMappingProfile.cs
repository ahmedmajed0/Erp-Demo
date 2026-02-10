using Domains.Entities.Settings;
using Shared.DTOs.Settings;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureSettingsMappings()
        {
            CreateMap<TbSetting, SettingDto>().ReverseMap();
        }
    }
}
