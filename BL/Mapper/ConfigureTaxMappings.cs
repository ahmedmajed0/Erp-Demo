using Domains.Entities.Tax;
using Shared.DTOs.Tax;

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
