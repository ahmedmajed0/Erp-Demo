using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.CustomerPaymentVoucher;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Sales.SalesReturn;
using BL.Contracts.Services.SupplierPaymentVoucher;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Views.Sales.SalesInvoice;
using Serilog;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Sales.SalesReturn
{
    public class SalesReturnQueryService : ISalesReturnQueryService
    {
        private readonly IVwSalesReturnDetailService _vwSalesReturnDetailService;
        private readonly ISalesReturnItemService _itemService;
        private readonly IAttachmentService _attachmentService;
        private readonly IVwCustomerPaymentDetailService _paymentService;
        private readonly ISalesReturnUsageService _returnUsageService;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IUnitOfWork _unitOfWork;


        public SalesReturnQueryService(
            IVwSalesReturnDetailService vwSalesReturnDetailService,
            ISalesReturnItemService itemService,
            IAttachmentService attachmentService,
            IVwCustomerPaymentDetailService paymentService,
            ISalesReturnUsageService returnUsageService,
            IBaseMapper mapper,
            ILogger logger,
            IUnitOfWork unitOfWork)
        {
            _vwSalesReturnDetailService = vwSalesReturnDetailService;
            _itemService = itemService;
            _attachmentService = attachmentService;
            _paymentService = paymentService;
            _returnUsageService = returnUsageService;
            _mapper = mapper;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<SalesReturnPreviewDto> GetSalesReturnePreviewAsync(Guid returnId)
        {
            try
            {

                var salesReturn = await _vwSalesReturnDetailService.FindByReturnIdAsync(returnId);
                var items = await _itemService.GetItemsByReturnIdAsync(returnId);
                var attachments = await _attachmentService.GetAttachmentsByReferenceIdAsync(returnId);
                var usages = (await _returnUsageService.GetUsagesBySalesReturnIdAsync(returnId)).ToList();

                // STEP 5: Construct and return the complete preview DTO
                return new SalesReturnPreviewDto
                {
                    SalesReturn = salesReturn,
                    Items = items,
                    Attachments = attachments,
                    Usages = usages
                };
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while preparing the previw model for sales return {returnId}");
                throw;
            }

        }

        public async Task<SalesInvoiceFullDto> GetInvoiceDetailsAsync(Guid invoiceId)
        {
            try
            {
                SalesInvoiceFullDto salesInvoiceFullDto = new SalesInvoiceFullDto();

                var originalInvoice = await _unitOfWork.Repository<VwSalesInvoiceDetail>().FindAsync(a => a.Id == invoiceId);
                salesInvoiceFullDto.Invoice = _mapper.MapModel<VwSalesInvoiceDetail, VwSalesInvoiceDetailDto>(originalInvoice);

                var originalInvoiceItems = await _unitOfWork.TableRepository<TbSalesInvoiceItem>().GetAsync(a => a.SalesInvoiceId == invoiceId);
                salesInvoiceFullDto.Items = _mapper.MapList<TbSalesInvoiceItem, SalesInvoiceItemDto>(originalInvoiceItems).ToList();

                salesInvoiceFullDto.Attachments = await _attachmentService.GetAttachmentsByReferenceIdAsync(invoiceId);

                return salesInvoiceFullDto;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while fetching invoice details for invoice {invoiceId}");
                throw;
            }
        }
    }
}
