using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Settings
{
    public class SettingDto : BaseDto
    {
        public string DefaultTimeZoneId { get; set; } = null!;
    }
}
