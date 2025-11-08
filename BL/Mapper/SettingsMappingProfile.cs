using Domains.Entities.Inventory;
using Domains.Entities.Settings;
using Domains.Procedures.Inventory;
using Domains.Views.Inventory;
using Domains.Views.Warehouse;
using Shared.DTOs.Inventory;
using Shared.DTOs.Settings;
using Shared.DTOs.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
