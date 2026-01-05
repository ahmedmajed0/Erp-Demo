using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.SupplierPaymentVoucher;
using Serilog;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.PurchaseReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseReturn
{
    public class PurchaseReturnQueryService : IPurchaseReturnQueryService
    {
        private readonly IVwPurchaseReturnDetailService _vwPurchaseReturnDetailService;
        private readonly IPurchaseReturnItemService _itemService;
        private readonly IAttachmentService _attachmentService;
        private readonly IVwSupplierPaymentDetailService _paymentService;
        private readonly IPurchaseReturnUsageService _returnUsageService;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;


        public PurchaseReturnQueryService(
            IVwPurchaseReturnDetailService vwPurchaseReturnDetailService,
            IPurchaseReturnItemService itemService,
            IAttachmentService attachmentService,
            IVwSupplierPaymentDetailService paymentService,
            IPurchaseReturnUsageService returnUsageService,
            IBaseMapper mapper,
            ILogger logger)
        {
            _vwPurchaseReturnDetailService = vwPurchaseReturnDetailService;
            _itemService = itemService;
            _attachmentService = attachmentService;
            _paymentService = paymentService;
            _returnUsageService = returnUsageService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PurchaseReturnPreviewDto> GetPurchaseReturnePreviewAsync(Guid returnId)
        {
            try
            {

                var purchaseReturn= await _vwPurchaseReturnDetailService.FindByReturnIdAsync(returnId);
                var items = await _itemService.GetItemsByReturnIdAsync(returnId);
                var attachments = await _attachmentService.GetAttachmentsByReferenceIdAsync(returnId);
                var usages = (await _returnUsageService.GetUsagesByPurchaseReturnIdAsync(returnId)).ToList();

                // STEP 5: Construct and return the complete preview DTO
                return new PurchaseReturnPreviewDto
                {
                    PurchaseReturn = purchaseReturn,
                    Items = items,
                    Attachments = attachments,
                    Usages = usages
                };
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while preparing the previw model for purchase return {returnId}");
                throw;
            }

        }
    }
}
