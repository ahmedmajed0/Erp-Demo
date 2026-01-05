using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using DAL.Contracts.Repositories;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Purchase.PurchaseReturn;
using Serilog;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseReturn
{
    public class VwPurchaseReturnDetailService : IVwPurchaseReturnDetailService
    {
        private readonly IRepository<VwPurchaseReturnDetail> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwPurchaseReturnDetailService(
            IPurchaseInvoiceItemService purchaseInvoiceItemService,
            IAttachmentService attachmentService,
            IRepository<VwPurchaseReturnDetail> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<VwPurchaseReturnDetailDto> FindByReturnIdAsync(Guid returnId)
        {
            try
            {
                var invoiceDetails = await _baseRepository.FindAsyncNoTracking(a => a.Id == returnId);
                return _mapper.MapModel<VwPurchaseReturnDetail, VwPurchaseReturnDetailDto>(invoiceDetails);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while getting VwPurchaseReturnDetails by returnId {returnId}");
                throw;
            }
        }
    }
}
