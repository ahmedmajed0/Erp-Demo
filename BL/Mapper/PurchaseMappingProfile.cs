using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Supplier;
using Domains.Procedures.Supplier;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Purchase.PurchaseOrder;
using Domains.Views.Purchase.PurchaseReturn;
using Domains.Views.Supplier;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Supplier;

namespace BL.Mapper
{

    public partial class MappingProfile
    {
        private void ConfigurePurchaseMappings()
        {

            // Supplier
            CreateMap<TbSupplier, SupplierDto>().ReverseMap();
            CreateMap<TbSupplierBalance, SupplierBalanceDto>().ReverseMap();
            CreateMap<VwSupplierWithBalance, VwSupplierWithBalanceDto>().ReverseMap();
            CreateMap<SpSupplierFinancialSummary, SpSupplierFinancialSummaryDto>().ReverseMap();

            //Purchase Invoice
            CreateMap<TbPurchaseInvoice, PurchaseInvoiceDto>().ReverseMap();
            CreateMap<VwPurchaseInvoice, VwPurchaseInvoiceDto>().ReverseMap();
            CreateMap<VwPurchaseInvoiceDetail, VwPurchaseInvoiceDetailDto>().ReverseMap();

            CreateMap<PurchaseInvoiceItemDto, TbPurchaseInvoiceItem>().ReverseMap();


            //Purchase Order
            CreateMap<TbPurchaseOrder, PurchaseOrderDto>().ReverseMap();
            CreateMap<PurchaseOrderItemDto, TbPurchaseOrderItem>().ReverseMap();
            CreateMap<VwPurchaseOrder, VwPurchaseOrderDto>().ReverseMap();
            CreateMap<VwPurchaseOrderDetail, VwPurchaseOrderDetailDto>().ReverseMap();

            //map po items and pi items
            CreateMap<TbPurchaseInvoiceItem, TbPurchaseOrderItem>().ReverseMap();
            CreateMap<TbPurchaseInvoice, TbPurchaseOrder>().ReverseMap();



            //Purchase Return
            CreateMap<TbPurchaseReturn, PurchaseReturnDto>().ReverseMap();
            CreateMap<TbPurchaseReturnItem, PurchaseReturnItemDto>().ReverseMap();
            CreateMap<VwPurchaseReturn, VwPurchaseReturnDto>().ReverseMap();
            CreateMap<VwPurchaseReturnDetail, VwPurchaseReturnDetailDto>().ReverseMap();
            CreateMap<TbPurchaseReturnUsage, PurchaseReturnUsageDto>().ReverseMap();
        }
    }
}
