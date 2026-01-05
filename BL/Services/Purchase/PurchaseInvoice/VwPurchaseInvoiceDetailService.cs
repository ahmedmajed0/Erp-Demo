using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using DAL.Contracts.Repositories;
using Domains.Views.Purchase.PurchaseInvoice;
using Serilog;
using Shared.DTOs.Purchase.PurchaseInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseInvoice
{
    public class VwPurchaseInvoiceDetailService : IVwPurchaseInvoiceDetailService
    {
        private readonly IRepository<VwPurchaseInvoiceDetail> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwPurchaseInvoiceDetailService(
            IPurchaseInvoiceItemService purchaseInvoiceItemService,
            IAttachmentService attachmentService,
            IRepository<VwPurchaseInvoiceDetail> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<VwPurchaseInvoiceDetailDto> FindByInvoiceIdAsync(Guid invoiceId)
        {
            try
            {
                var invoiceDetails = await _baseRepository.FindAsyncNoTracking(a => a.Id == invoiceId);
                return _mapper.MapModel<VwPurchaseInvoiceDetail, VwPurchaseInvoiceDetailDto>(invoiceDetails);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while getting VwPurchaseInvoiceDetails by InvoiceId {invoiceId}");
                throw ;
            }
        }
    }
}
