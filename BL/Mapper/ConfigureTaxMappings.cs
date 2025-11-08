using Domains.Entities.Organization;
using Domains.Entities.Tax;
using Shared.DTOs.Organization;
using Shared.DTOs.Tax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureTaxMappings()
        {
            // Tax mappings
            CreateMap<TbTax, TaxDto>().ReverseMap();

        }
    }
}
