using Domains.Entities.Category;
using Domains.Entities.Product;
using Domains.Entities.Unit;
using Domains.Procedures.Product;
using Domains.Views.Product;
using Shared.DTOs.Category;
using Shared.DTOs.Product;
using Shared.DTOs.Unit;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureProductMappings()
        {
            //Product Mappings
            CreateMap<TbProduct, ProductDto>().ReverseMap();
            CreateMap<VwProduct, VwProductDto>().ReverseMap();
            CreateMap<SpGetProduct, SpGetProductDto>().ReverseMap();

            // Category Mappings
            CreateMap<TbCategory, CategoryDto>().ReverseMap();

            // Unit Mappings
            CreateMap<TbUnit, UnitDto>().ReverseMap();
        }
    }
}
