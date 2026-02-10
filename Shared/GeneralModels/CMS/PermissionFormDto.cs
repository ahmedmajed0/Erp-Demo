using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.GeneralModels.CMS
{
    public class PermissionFormDto
    {
        public Guid RoleId { get; set; }
        public string RoleName { get; set; }
        public List<CheckBoxDto> RoleClaims { get; set; }
    }
}
