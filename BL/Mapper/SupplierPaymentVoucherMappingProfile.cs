using Domains.Entities.SupplierPaymentVoucher;
using Domains.Views.SupplierPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureSupplierPaymentVoucherMappings()
        {

            CreateMap<TbSupplierPaymentVoucher, SupplierPaymentVoucherDto>().ReverseMap();
            CreateMap<TbSupplierPaymentVoucherItem, SupplierPaymentVoucherItemDto>().ReverseMap();
            CreateMap<VwSupplierPaymentDetail, VwSupplierPaymentDetailDto>().ReverseMap();
            CreateMap<VwSupplierPayment, VwSupplierPaymentDto>().ReverseMap();
        }
    }
}
