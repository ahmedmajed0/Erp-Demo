using AutoMapper;

namespace BL.Mapper
{
    // Main mapping profile file (MappingProfile.cs)
    public partial class MappingProfile : Profile
    {
        public MappingProfile()
        {
            ConfigureTaxMappings();
            ConfigureUserMappings();
            ConfigurePlanMappings();
            ConfigureSalesMappings();
            ConfigureProductMappings();
            ConfigureSettingsMappings();
            ConfigurePurchaseMappings();
            ConfigureInventoryMappings();
            ConfigureWarehouseMappings();
            ConfigureAccountingMappings();
            ConfigureOrganizationMappings();
            ConfigureSubscriptionMappings();
            ConfigureCommonEntitiesMappings();
            ConfigureSupplierPaymentVoucherMappings();
        }
    }
}
