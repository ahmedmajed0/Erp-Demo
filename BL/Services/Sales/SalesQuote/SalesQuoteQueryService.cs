using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Sales.SalesQuote;
using BL.Contracts.Services.SupplierPaymentVoucher;
using Serilog;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Sales.SalesQuote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Sales.SalesQuote
{
    public class SalesQuoteQueryService : ISalesQuoteQueryService
    {
        private readonly IVwSalesQuoteDetailService _vwSalesQuoteDetailService;
        private readonly ISalesQuoteItemService _itemService;
        private readonly IAttachmentService _attachmentService;
        private readonly IVwSupplierPaymentDetailService _paymentService;
        private readonly IPurchaseReturnUsageService _returnUsageService;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;


        public SalesQuoteQueryService(
            IVwSalesQuoteDetailService vwSalesQuoteDetailService,
            ISalesQuoteItemService itemService,
            IAttachmentService attachmentService,
            IVwSupplierPaymentDetailService paymentService,
            IPurchaseReturnUsageService returnUsageService,
            IBaseMapper mapper,
            ILogger logger)
        {
            _vwSalesQuoteDetailService = vwSalesQuoteDetailService;
            _itemService = itemService;
            _attachmentService = attachmentService;
            _paymentService = paymentService;
            _returnUsageService = returnUsageService;
            _mapper = mapper;
            _logger = logger;
        }


        public async Task<SalesQuotePreviewDto> GetSalesQuotePreviewAsync(Guid salesQuoteId)
        {
            try
            {
                // STEP 1: Fetch invoice header sequentially (REQUIRED to avoid DbContext conflicts)
                // This query completes before parallel queries start, preventing threading issues
                // between the view (VwPurchaseInvoiceDetail) and items table (TbPurchaseInvoiceItem)

                var salesQuote = await _vwSalesQuoteDetailService.FindBySalesQuoteIdAsync(salesQuoteId);
                var items = await _itemService.GetItemsBySalesQuoteIdAsync(salesQuoteId);
                var attachments = await _attachmentService.GetAttachmentsByReferenceIdAsync(salesQuoteId);

                // STEP 5: Construct and return the complete preview DTO
                return new SalesQuotePreviewDto
                {
                    SalesQuote = salesQuote,
                    Items = items,
                    Attachments = attachments,
                };
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while preparing the previw model for sales quote id {salesQuoteId}");
                throw;
            }

        }
    }
}
