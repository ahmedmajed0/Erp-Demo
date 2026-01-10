using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.CustomerPaymentVoucher;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Contracts.Services.Sales.SalesReturn;
using BL.Contracts.Services.SupplierPaymentVoucher;
using Serilog;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Sales.SalesInvoice
{
    public class SalesInvoiceQueryService : ISalesInvoiceQueryService
    {
        private readonly IVwSalesInvoiceDetailService _vwInvoiceDetilsService;
        private readonly ISalesInvoiceItemService _itemService;
        private readonly IAttachmentService _attachmentService;
        private readonly IVwCustomerPaymentDetailService _paymentService;
        private readonly ISalesReturnUsageService _returnUsageService;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public SalesInvoiceQueryService(
            IVwSalesInvoiceDetailService vwInvoiceDetilsService,
            ISalesInvoiceItemService itemService,
            IAttachmentService attachmentService,
            IVwCustomerPaymentDetailService paymentService,
            ISalesReturnUsageService returnUsageService,
            IBaseMapper mapper,
            ILogger logger)
        {
            _vwInvoiceDetilsService = vwInvoiceDetilsService;
            _itemService = itemService;
            _attachmentService = attachmentService;
            _paymentService = paymentService;
            _returnUsageService = returnUsageService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<SalesInvoicePreviewDto> GetSalesInvoicePreviewAsync(Guid invoiceId)
        {
            try
            {
                var invoice = await _vwInvoiceDetilsService.FindBySalesInvoiceIdAsync(invoiceId);

                var items = await _itemService.GetItemsBySalesInvoiceIdAsync(invoiceId);
                var attachments = await _attachmentService.GetAttachmentsByReferenceIdAsync(invoiceId);
                var payments = await _paymentService.GetBySalesInvoiceIdAsync(invoiceId);
                var returns = await _returnUsageService.GetUsagesByInvoiceAsync(invoiceId);


                // STEP 5: Construct and return the complete preview DTO
                return new SalesInvoicePreviewDto
                {
                    Invoice = invoice,
                    Items = items,
                    Attachments = attachments,
                    CustomerPayments = payments,
                    SalesReturnUsages = returns,
                    CustomerPaymentVoucher = new CustomerPaymentVoucherDto
                    {
                        SalesInvoiceIds = new List<Guid> { invoice.Id },
                        CustomerId = invoice.CustomerId,
                        OrganizationId = invoice.OrganizationId
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while preparing the previw model for invoice {invoiceId}");
                throw;
            }

        }

    }
}
