using Domains.Entities.Attachment;
using Domains.Entities.CommonEntities;
using Domains.Entities.Inventory;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.PaymentTerm;
using Domains.Entities.Supplier;
using Domains.Procedures.Inventory;
using Domains.Procedures.Supplier;
using Domains.Views.Inventory;
using Domains.Views.Inventory.InventoryCount;
using Domains.Views.Warehouse;
using Shared.DTOs.Attachment;
using Shared.DTOs.CommonEntities;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.PaymentTerm;
using Shared.DTOs.Supplier;
using Shared.DTOs.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Mapper
{

    public partial class MappingProfile
    {
        private void ConfigureCommonEntitiesMappings()
        {
            // Supplier
            CreateMap<TbSupplier, SupplierDto>().ReverseMap();
            CreateMap<SpGetSupplierWithBalance, SpGetSupplierWithBalanceDto>().ReverseMap();

            CreateMap<TbAddress, AddressDto>().ReverseMap();
            CreateMap<TbBankAccount, BankAccountDto>().ReverseMap();
            CreateMap<TbContactInfo, ContactInfoDto>().ReverseMap();


            CreateMap<TbPaymentTerm, PaymentTermDto>().ReverseMap();
            CreateMap<TbAttachment, AttachmentDto>().ReverseMap();
        }
    }
}
