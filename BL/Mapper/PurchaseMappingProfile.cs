using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesReturn;
using Domains.Entities.Supplier;
using Domains.Procedures.Supplier;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Purchase.PurchaseOrder;
using Domains.Views.Purchase.PurchaseReturn;
using Domains.Views.Sales.SalesInvoice;
using Domains.Views.Supplier;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.Supplier;
using Shared.DTOs.Supplier.Balance;
using Shared.DTOs.Supplier.Procedures;
using Shared.DTOs.Supplier.Views;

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

            CreateMap<TbPurchaseInvoice, PurchaseInvoiceDto>()
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc))
                .ForMember(dest => dest.SupplyDate, opt => opt.MapFrom(src => src.SupplyDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.IssueDateUtc, opt => opt.MapFrom(src => src.IssueDate))
                .ForMember(dest => dest.DueDateUtc, opt => opt.MapFrom(src => src.DueDate))
                .ForMember(dest => dest.SupplyDateUtc, opt => opt.MapFrom(src => src.SupplyDate));


            CreateMap<VwPurchaseInvoice, VwPurchaseInvoiceDto>()
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc))
                .ForMember(dest => dest.SupplyDate, opt => opt.MapFrom(src => src.SupplyDateUtc));

            CreateMap<VwPurchaseInvoiceDetail, VwPurchaseInvoiceDetailDto>().ReverseMap();

            CreateMap<PurchaseInvoiceItemDto, TbPurchaseInvoiceItem>().ReverseMap();


            //Purchase Order
            CreateMap<TbPurchaseOrder, PurchaseOrderDto>()
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.IssueDateUtc, opt => opt.MapFrom(src => src.IssueDate))
                .ForMember(dest => dest.DueDateUtc, opt => opt.MapFrom(src => src.DueDate));


            CreateMap<PurchaseOrderItemDto, TbPurchaseOrderItem>().ReverseMap();
            CreateMap<VwPurchaseOrder, VwPurchaseOrderDto>().ReverseMap();
            CreateMap<VwPurchaseOrderDetail, VwPurchaseOrderDetailDto>().ReverseMap();

            //map po items and pi items
            CreateMap<TbPurchaseInvoiceItem, TbPurchaseOrderItem>().ReverseMap();
            CreateMap<TbPurchaseInvoice, TbPurchaseOrder>().ReverseMap();




            //Purchase Return

            CreateMap<TbPurchaseReturn, PurchaseReturnDto>()
                .ForMember(dest => dest.ReturnDate, opt => opt.MapFrom(src => src.ReturnDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.ReturnDateUtc, opt => opt.MapFrom(src => src.ReturnDate));

            CreateMap<TbPurchaseReturnItem, PurchaseReturnItemDto>().ReverseMap();
            CreateMap<VwPurchaseReturn, VwPurchaseReturnDto>().ReverseMap();
            CreateMap<VwPurchaseReturnDetail, VwPurchaseReturnDetailDto>().ReverseMap();
            CreateMap<TbPurchaseReturnUsage, PurchaseReturnUsageDto>().ReverseMap();
        }
    }
}
