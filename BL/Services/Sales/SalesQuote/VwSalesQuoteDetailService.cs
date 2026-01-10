using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Sales.SalesQuote;
using DAL.Contracts.Repositories;
using Domains.Views.Purchase.PurchaseOrder;
using Domains.Views.Sales.SalesQuote;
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
    public class VwSalesQuoteDetailService : IVwSalesQuoteDetailService
    {
        private readonly IRepository<VwSalesQuoteDetail> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwSalesQuoteDetailService(
            IPurchaseInvoiceItemService purchaseInvoiceItemService,
            IAttachmentService attachmentService,
            IRepository<VwSalesQuoteDetail> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<VwSalesQuoteDetailDto> FindBySalesQuoteIdAsync(Guid salesQuoteId)
        {
            try
            {
                var salesQuoteDetails = await _baseRepository.FindAsyncNoTracking(a => a.Id == salesQuoteId);
                return _mapper.MapModel<VwSalesQuoteDetail, VwSalesQuoteDetailDto>(salesQuoteDetails);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while getting FindBySalesQuoteIdAsync by id  {salesQuoteId}");

                throw;
            }
        }
    }
}
