using Domains.Entities.Category;
using Domains.Entities.Organization;
using Domains.Entities.Product;
using Domains.Entities.Unit;
using Domains.Views.Product;
using Shared.DTOs.Category;
using Shared.DTOs.Organization;
using Shared.DTOs.Product;
using Shared.DTOs.Unit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureProductMappings()
        {
            //Product Mappings
            CreateMap<TbProduct, ProductDto>().ReverseMap();
            CreateMap<VwProduct, VwProductDto>().ReverseMap();

            // Category Mappings
            CreateMap<TbCategory, CategoryDto>().ReverseMap();

            // Unit Mappings
            CreateMap<TbUnit, UnitDto>().ReverseMap();
        }
    }
}
