using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Package;
using Domains.Views.Accounting;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Package;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Mapper
{

    public partial class MappingProfile
    {
        private void ConfigureAccountingMappings()
        {

            CreateMap<TbChartOfAccount, ChartOfAccountDto>().ReverseMap();
            CreateMap<VwChartOfAccount, VwChartOfAccountDto>().ReverseMap();
        }
    }
}
