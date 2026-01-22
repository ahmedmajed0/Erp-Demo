using Domains.Entities.Customer;
using Domains.Entities.CustomerPaymentVoucher;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesQuote;
using Domains.Entities.Sales.SalesReturn;
using Domains.Procedures.Customer;
using Domains.Views.CustomerPaymentVoucher;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Purchase.PurchaseOrder;
using Domains.Views.Purchase.PurchaseReturn;
using Domains.Views.Sales.SalesInvoice;
using Domains.Views.Sales.SalesQuote;
using Domains.Views.Sales.SalesReturn;
using Shared.DTOs.Customer;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesQuote;
using Shared.DTOs.Sales.SalesReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureSalesMappings()
        {
            CreateMap<TbCustomer, CustomerDto>().ReverseMap();
            CreateMap<TbCustomerTransaction, CustomerTransactionDto>().ReverseMap();
            CreateMap<SpGetCustomersWithBalance, SpGetCustomersWithBalanceDto>().ReverseMap();

            //Sales Quote
            CreateMap<TbSalesQuote, SalesQuoteDto>().ReverseMap();
            CreateMap<TbSalesQuoteItem, SalesQuoteItemDto>().ReverseMap();
            CreateMap<VwSalesQuoteDetail, VwSalesQuoteDetailDto>().ReverseMap();

            //Sales Invoice
            CreateMap<TbSalesInvoice, SalesInvoiceDto>().ReverseMap();
            CreateMap<TbSalesInvoiceItem, SalesInvoiceItemDto>().ReverseMap();
            CreateMap<VwSalesInvoiceDetail, VwSalesInvoiceDetailDto>().ReverseMap();

            //Sales Return
            CreateMap<TbSalesReturn, SalesReturnDto>().ReverseMap();
            CreateMap<TbSalesReturnItem, SalesReturnItemDto>().ReverseMap();
            CreateMap<TbSalesReturnUsage, SalesReturnUsageDto>().ReverseMap();
            CreateMap<VwSalesReturn, VwSalesReturnDto>().ReverseMap();
            CreateMap<VwSalesReturnDetail, VwSalesReturnDetailDto>().ReverseMap();
            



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
