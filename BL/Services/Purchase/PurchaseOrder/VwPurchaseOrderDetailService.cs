using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using DAL.Contracts.Repositories;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Purchase.PurchaseOrder;
using Serilog;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseOrder
{
    public class VwPurchaseOrderDetailService : IVwPurchaseOrderDetailService
    {
        private readonly IRepository<VwPurchaseOrderDetail> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwPurchaseOrderDetailService(
            IPurchaseInvoiceItemService purchaseInvoiceItemService,
            IAttachmentService attachmentService,
            IRepository<VwPurchaseOrderDetail> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<VwPurchaseOrderDetailDto> FindByOrderIdAsync(Guid orderId)
        {
            try
            {
                var invoiceDetails = await _baseRepository.FindAsyncNoTracking(a => a.Id == orderId);
                return _mapper.MapModel<VwPurchaseOrderDetail, VwPurchaseOrderDetailDto>(invoiceDetails);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while getting FindByOrderIdAsync by orderId  {orderId}");

                throw;
            }
        }
    }
}
