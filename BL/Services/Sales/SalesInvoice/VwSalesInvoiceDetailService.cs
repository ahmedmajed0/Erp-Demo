using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Sales.SalesInvoice;
using DAL.Contracts.Repositories;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Sales.SalesInvoice;
using Serilog;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Sales.SalesInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Sales.SalesInvoice
{
    public class VwSalesInvoiceDetailService : IVwSalesInvoiceDetailService
    {
        private readonly IRepository<VwSalesInvoiceDetail> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwSalesInvoiceDetailService(
            IPurchaseInvoiceItemService purchaseInvoiceItemService,
            IAttachmentService attachmentService,
            IRepository<VwSalesInvoiceDetail> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<VwSalesInvoiceDetailDto> FindBySalesInvoiceIdAsync(Guid salesInvoiceId)
        {
            try
            {
                var invoiceDetails = await _baseRepository.FindAsyncNoTracking(a => a.Id == salesInvoiceId);
                return _mapper.MapModel<VwSalesInvoiceDetail, VwSalesInvoiceDetailDto>(invoiceDetails);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while getting FindBySalesInvoiceIdAsync by SalesInvoiceId {salesInvoiceId}");
                throw;
            }
        }
    }
}
