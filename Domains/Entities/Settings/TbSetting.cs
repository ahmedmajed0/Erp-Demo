using Domains.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Settings
{
    public class TbSetting : BaseEntity
    {
        public string DefaultTimeZoneId { get; set; } = null!;
    }
}
