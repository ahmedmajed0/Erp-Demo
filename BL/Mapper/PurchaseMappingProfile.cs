using Domains.Entities.Inventory;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Procedures.Inventory;
using Domains.Views.Inventory;
using Domains.Views.Inventory.InventoryCount;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Purchase.PurchaseOrder;
using Domains.Views.Purchase.PurchaseReturn;
using Domains.Views.Warehouse;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.PurchaseReturn;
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
        private void ConfigurePurchaseMappings()
        {
            //Purchase Invoice
            CreateMap<TbPurchaseInvoice, PurchaseInvoiceDto>().ReverseMap();
            CreateMap<VwPurchaseInvoice, VwPurchaseInvoiceDto>().ReverseMap();

            CreateMap<PurchaseInvoiceItemDto, TbPurchaseInvoiceItem>()
            .ForMember(dest => dest.InvoiceId,
                       opt => opt.MapFrom(src => src.PurchaseInvoiceId))
            .ReverseMap()
            .ForMember(dest => dest.PurchaseInvoiceId,
                       opt => opt.MapFrom(src => src.InvoiceId));

            //Purchase Order
            CreateMap<TbPurchaseInvoice, PurchaseOrderDto>().ReverseMap();
            CreateMap<VwPurchaseOrder, VwPurchaseOrderDto>().ReverseMap();

            CreateMap<PurchaseOrderItemDto, TbPurchaseInvoiceItem>()
                .ForMember(dest => dest.InvoiceId,
                           opt => opt.MapFrom(src => src.PurchaseOrderId))
                .ReverseMap()
                .ForMember(dest => dest.PurchaseOrderId,
                           opt => opt.MapFrom(src => src.InvoiceId));

            //Purchase Return
            CreateMap<TbPurchaseReturn, PurchaseReturnDto>().ReverseMap();
            CreateMap<TbPurchaseReturnItem, PurchaseReturnItemDto>().ReverseMap();
            CreateMap<VwPurchaseReturn, VwPurchaseReturnDto>().ReverseMap();
            CreateMap<TbPurchaseReturnUsage, PurchaseReturnUsageDto>().ReverseMap();
        }
    }
}
