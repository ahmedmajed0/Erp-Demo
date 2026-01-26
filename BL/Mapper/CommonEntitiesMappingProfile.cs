using Domains.Entities.Attachment;
using Domains.Entities.CommonEntities;
using Domains.Entities.PaymentTerm;
using Shared.DTOs.Attachment;
using Shared.DTOs.CommonEntities;
using Shared.DTOs.PaymentTerm;

namespace BL.Mapper
{

    public partial class MappingProfile
    {
        private void ConfigureCommonEntitiesMappings()
        {

            CreateMap<TbAddress, AddressDto>().ReverseMap();
            CreateMap<TbBankAccount, BankAccountDto>().ReverseMap();
            CreateMap<TbContactInfo, ContactInfoDto>().ReverseMap();


            CreateMap<TbPaymentTerm, PaymentTermDto>().ReverseMap();
            CreateMap<TbAttachment, AttachmentDto>().ReverseMap();
        }
    }
}
