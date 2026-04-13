using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Purchase.Supplier;
using Domains.Entities.Purchase.SupplierPayment;
using Domains.Procedures.Supplier;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Purchase.PurchaseOrder;
using Domains.Views.Purchase.PurchaseReturn;
using Domains.Views.Purchase.Supplier;
using Domains.Views.Purchase.SupplierPayment;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.Supplier;
using Shared.DTOs.Purchase.Supplier.Balance;
using Shared.DTOs.Purchase.SupplierPayments;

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

            /**********************************************************************************************/

            //Supplier Payments
            CreateMap<TbSupplierPayment, SupplierPaymentDto>()
                .ForMember(dest => dest.PaymentDate, opt => opt.MapFrom(src => src.PaymentDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.PaymentDateUtc, opt => opt.MapFrom(src => src.PaymentDate));

            CreateMap<TbSupplierPaymentItem, SupplierPaymentItemDto>().ReverseMap();

            CreateMap<VwSupplierPaymentDetail, VwSupplierPaymentDetailDto>()
                .ForMember(dest => dest.PaymentDate, opt => opt.MapFrom(src => src.PaymentDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.PaymentDateUtc, opt => opt.MapFrom(src => src.PaymentDate))
                .ForMember(dest => dest.DueDateUtc, opt => opt.MapFrom(src => src.DueDate));


            CreateMap<VwSupplierPayment, VwSupplierPaymentDto>()
                .ForMember(dest => dest.PaymentDate, opt => opt.MapFrom(src => src.PaymentDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.PaymentDateUtc, opt => opt.MapFrom(src => src.PaymentDate));

            /**********************************************************************************************/

            //Purchase Invoice
            CreateMap<TbPurchaseInvoice, PurchaseInvoiceDto>()
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc))
                .ForMember(dest => dest.SupplyDate, opt => opt.MapFrom(src => src.SupplyDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.IssueDateUtc, opt => opt.MapFrom(src => src.IssueDate))
                .ForMember(dest => dest.DueDateUtc, opt => opt.MapFrom(src => src.DueDate))
                .ForMember(dest => dest.SupplyDateUtc, opt => opt.MapFrom(src => src.SupplyDate));

            CreateMap<VwPurchaseInvoiceDetail, VwPurchaseInvoiceDetailDto>()
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc))
                .ForMember(dest => dest.SupplyDate, opt => opt.MapFrom(src => src.SupplyDateUtc));

            CreateMap<PurchaseInvoiceItemDto, TbPurchaseInvoiceItem>().ReverseMap();


            /**********************************************************************************************/


            //Purchase Order
            CreateMap<TbPurchaseOrder, PurchaseOrderDto>()
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.IssueDateUtc, opt => opt.MapFrom(src => src.IssueDate))
                .ForMember(dest => dest.DueDateUtc, opt => opt.MapFrom(src => src.DueDate));

            CreateMap<VwPurchaseOrderDetail, VwPurchaseOrderDetailDto>()
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.IssueDateUtc, opt => opt.MapFrom(src => src.IssueDate))
                .ForMember(dest => dest.DueDateUtc, opt => opt.MapFrom(src => src.DueDate));


            CreateMap<PurchaseOrderItemDto, TbPurchaseOrderItem>().ReverseMap();

            //map po items and pi items
            CreateMap<TbPurchaseInvoiceItem, TbPurchaseOrderItem>().ReverseMap();
            CreateMap<TbPurchaseOrder, TbPurchaseInvoice>()
                .ForMember(dest => dest.Supplier, opt => opt.Ignore())
                .ForMember(dest => dest.Organization, opt => opt.Ignore())
                .ForMember(dest => dest.Warehouse, opt => opt.Ignore())
                .ForMember(dest => dest.PurchaseInvoiceItems, opt => opt.Ignore())
                .ForMember(dest => dest.PurchaseReturns, opt => opt.Ignore())
                .ForMember(dest => dest.SupplierPaymentVoucherItems, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SupplyDateUtc, opt => opt.Ignore())
                .ForMember(dest => dest.ConvertedFromPOId, opt => opt.Ignore())
                .ForMember(dest => dest.RemainingAmountToPay, opt => opt.Ignore())
                .ForMember(dest => dest.PaymentStatus, opt => opt.Ignore());


            /**********************************************************************************************/

            //Purchase Return

            CreateMap<TbPurchaseReturn, PurchaseReturnDto>()
                .ForMember(dest => dest.ReturnDate, opt => opt.MapFrom(src => src.ReturnDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.ReturnDateUtc, opt => opt.MapFrom(src => src.ReturnDate));

            CreateMap<TbPurchaseReturnItem, PurchaseReturnItemDto>().ReverseMap();

            CreateMap<VwPurchaseReturnDetail, VwPurchaseReturnDetailDto>()
                .ForMember(dest => dest.ReturnDate, opt => opt.MapFrom(src => src.ReturnDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.ReturnDateUtc, opt => opt.MapFrom(src => src.ReturnDate));

            CreateMap<TbPurchaseReturnUsage, PurchaseReturnUsageDto>()
                .ForMember(dest => dest.UsedDate, opt => opt.MapFrom(src => src.UsedDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.UsedDateUtc, opt => opt.MapFrom(src => src.UsedDate));

            /**********************************************************************************************/
        }
    }
}
