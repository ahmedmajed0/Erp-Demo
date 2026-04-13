using Domains.Entities.CustomerPaymentVoucher;
using Domains.Entities.Sales.Customer;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesQuote;
using Domains.Entities.Sales.SalesReturn;
using Domains.Procedures.Customer;
using Domains.Views.CustomerPaymentVoucher;
using Domains.Views.Sales.Customer;
using Domains.Views.Sales.SalesInvoice;
using Domains.Views.Sales.SalesQuote;
using Domains.Views.Sales.SalesReturn;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.Sales.Customer;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesQuote;
using Shared.DTOs.Sales.SalesReturn;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureSalesMappings()
        {
            //Customer
            CreateMap<TbCustomer, CustomerDto>().ReverseMap();
            CreateMap<VwCustomersWithBalance, VwCustomersWithBalanceDto>().ReverseMap();
            CreateMap<SpGetCustomerFinancialSummary, SpGetCustomerFinancialSummaryDto>().ReverseMap();
            /**********************************************************************************************/

            /**********************************************************************************************/
            //Sales Quote
            CreateMap<TbSalesQuote, SalesQuoteDto>()
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.IssueDateUtc, opt => opt.MapFrom(src => src.IssueDate))
                .ForMember(dest => dest.DueDateUtc, opt => opt.MapFrom(src => src.DueDate));

            CreateMap<TbSalesQuoteItem, SalesQuoteItemDto>().ReverseMap();
            CreateMap<VwSalesQuoteDetail, VwSalesQuoteDetailDto>()
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc));
            /**********************************************************************************************/


            /**********************************************************************************************/
            //Sales Invoice
            CreateMap<TbSalesInvoiceItem, SalesInvoiceItemDto>().ReverseMap();
            CreateMap<TbSalesInvoice, SalesInvoiceDto>()
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc))
                .ForMember(dest => dest.SupplyDate, opt => opt.MapFrom(src => src.SupplyDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.IssueDateUtc, opt => opt.MapFrom(src => src.IssueDate))
                .ForMember(dest => dest.DueDateUtc, opt => opt.MapFrom(src => src.DueDate))
                .ForMember(dest => dest.SupplyDateUtc, opt => opt.MapFrom(src => src.SupplyDate));

            CreateMap<VwSalesInvoiceDetail, VwSalesInvoiceDetailDto>()
                .ForMember(dest => dest.IssueDate, opt => opt.MapFrom(src => src.IssueDateUtc))
                .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateUtc))
                .ForMember(dest => dest.SupplyDate, opt => opt.MapFrom(src => src.SupplyDateUtc));
            /**********************************************************************************************/



            /**********************************************************************************************/
            //Sales Return
            CreateMap<TbSalesReturn, SalesReturnDto>()
                .ForMember(dest => dest.ReturnDate, opt => opt.MapFrom(src => src.ReturnDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.ReturnDateUtc, opt => opt.MapFrom(src => src.ReturnDate));


            CreateMap<TbSalesReturnItem, SalesReturnItemDto>().ReverseMap();
            CreateMap<TbSalesReturnUsage, SalesReturnUsageDto>()
                .ForMember(dest => dest.UsedDate, opt => opt.MapFrom(src => src.UsedDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.UsedDateUtc, opt => opt.MapFrom(src => src.UsedDate));

            CreateMap<VwSalesReturnDetail, VwSalesReturnDetailDto>()
                .ForMember(dest => dest.ReturnDate, opt => opt.MapFrom(src => src.ReturnDateUtc));




            //Map entities to each other
            CreateMap<TbSalesQuoteItem, TbSalesInvoiceItem>().ReverseMap();
            CreateMap<TbSalesInvoice, TbSalesQuote>().ReverseMap();


            //Customer Payment Voucher
            CreateMap<TbCustomerPaymentVoucher, CustomerPaymentVoucherDto>().ReverseMap();
            CreateMap<TbCustomerPaymentVoucherItem, CustomerPaymentVoucherItemDto>().ReverseMap();
            CreateMap<VwCustomerPayment, VwCustomerPaymentDto>().ReverseMap();
            CreateMap<VwCustomerPaymentDetail, VwCustomerPaymentDetailDto>().ReverseMap();

        }
    }
}
