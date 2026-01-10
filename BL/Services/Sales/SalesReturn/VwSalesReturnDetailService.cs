using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Sales.SalesReturn;
using DAL.Contracts.Repositories;
using Domains.Views.Purchase.PurchaseReturn;
using Domains.Views.Sales.SalesReturn;
using Serilog;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Sales.SalesReturn
{
    public class VwSalesReturnDetailService : IVwSalesReturnDetailService
    {
        private readonly IRepository<VwSalesReturnDetail> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwSalesReturnDetailService(
            IPurchaseInvoiceItemService purchaseInvoiceItemService,
            IAttachmentService attachmentService,
            IRepository<VwSalesReturnDetail> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<VwSalesReturnDetailDto> FindByReturnIdAsync(Guid returnId)
        {
            try
            {
                var invoiceDetails = await _baseRepository.FindAsyncNoTracking(a => a.Id == returnId);
                return _mapper.MapModel<VwSalesReturnDetail, VwSalesReturnDetailDto>(invoiceDetails);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while getting VwSalesReturnDetails by returnId {returnId}");
                throw;
            }
        }
    }
}
