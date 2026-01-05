using Domains.Entities.Inventory;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.SupplierPaymentVoucher;
using Domains.Procedures.Inventory;
using Domains.Procedures.Supplier;
using Domains.Views.Inventory;
using Domains.Views.Inventory.InventoryCount;
using Domains.Views.SupplierPaymentVoucher;
using Domains.Views.Warehouse;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Supplier;
using Shared.DTOs.SupplierPaymentVoucher;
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
        private void ConfigureSupplierPaymentVoucherMappings()
        {

            CreateMap<TbSupplierPaymentVoucher, SupplierPaymentVoucherDto>().ReverseMap();
            CreateMap<TbSupplierPaymentVoucherItem, SupplierPaymentVoucherItemDto>().ReverseMap();
            CreateMap<VwSupplierPaymentDetail, VwSupplierPaymentDetailDto>().ReverseMap();
            CreateMap<VwSupplierPayment, VwSupplierPaymentDto>().ReverseMap();
        }
    }
}
