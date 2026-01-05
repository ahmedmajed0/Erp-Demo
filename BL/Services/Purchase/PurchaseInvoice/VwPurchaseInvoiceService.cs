using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Extensions;
using BL.Services.Attachment;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using DAL.Contracts.Repositories;
using DAL.Exceptions;
using DAL.Models;
using Domains.Entities.Attachment;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Purchase.PurchaseOrder;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseInvoice
{
    public class VwPurchaseInvoiceService : IVwPurchaseInvoiceService
    {
        private readonly IPurchaseInvoiceItemService _purchaseInvoiceItemService;
        private readonly IAttachmentService _attachmentService;
        private readonly IRepository<VwPurchaseInvoice> _baseRepository;
        private readonly IRepository<VwPurchaseInvoiceDetail> _invoiceDetailsRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwPurchaseInvoiceService(
            IPurchaseInvoiceItemService purchaseInvoiceItemService,
            IAttachmentService attachmentService,
            IRepository<VwPurchaseInvoice> baseRepository,
            IRepository<VwPurchaseInvoiceDetail> invoiceDetailsRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _purchaseInvoiceItemService = purchaseInvoiceItemService;
            _attachmentService = attachmentService;
            _baseRepository = baseRepository;
            _invoiceDetailsRepository = invoiceDetailsRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedDataModel<VwPurchaseInvoiceDto>> GetPageAsync(PurchaseSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            var searchModel = criteriaModel as PurchaseSearchDto;

            Expression<Func<VwPurchaseInvoice, bool>> filter = x => x.IsDeleted == false;

            if (searchModel != null)
            {
                if (searchModel.SupplierId.HasValue)
                {
                    filter = filter.And(x => x.SupplierId == searchModel.SupplierId.Value);
                }

                if (searchModel.WarehouseId.HasValue)
                {
                    filter = filter.And(x => x.WarehouseId == searchModel.WarehouseId.Value);
                }

                if (searchModel.Status.HasValue)
                {
                    filter = filter.And(x => x.Status == searchModel.Status.Value);
                }

                if (searchModel.PaymentStatus.HasValue)
                {
                    filter = filter.And(x => x.PaymentStatus == searchModel.PaymentStatus.Value);
                }

                if (!string.IsNullOrWhiteSpace(searchModel.ReferenceCode))
                {
                    var refTerm = searchModel.ReferenceCode.Trim().ToLower();
                    filter = filter.And(x => x.ReferenceCode != null && x.ReferenceCode.ToLower().Contains(refTerm));
                }

                if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
                {
                    var term = searchModel.SearchTerm.Trim().ToLower();
                    filter = filter.And(x =>
                        (x.ReferenceCode != null && x.ReferenceCode.ToLower().Contains(term)) ||
                        (x.SupplierName != null && x.SupplierName.ToLower().Contains(term)));
                }

                if (searchModel.StartDate.HasValue)
                {
                    var dateFromLocal = searchModel.StartDate.Value.Date;
                    filter = filter.And(x => x.IssueDate >= dateFromLocal);
                }

                if (searchModel.EndDate.HasValue)
                {
                    var dateToLocal = searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                    filter = filter.And(x => x.IssueDate <= dateToLocal);
                }
            }

            var result = await _baseRepository.GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.IssueDate));

            var dtos = _mapper.MapList<VwPurchaseInvoice, VwPurchaseInvoiceDto>(result.Items);

            return new PaginatedDataModel<VwPurchaseInvoiceDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }

        public async Task<PurchaseInvoiceFullDto> GetInvoiceDetailsAsync(Guid invoiceId)
        {
            var detailsDto = new PurchaseInvoiceFullDto();

            var purchaseInvoice = await _invoiceDetailsRepository.FindAsync(a => a.Id == invoiceId);

            if (purchaseInvoice == null)
                throw new NotFoundException("Purchase invoice not found.", _logger);

            detailsDto.Invoice = _mapper.MapModel<VwPurchaseInvoiceDetail, VwPurchaseInvoiceDetailDto>(purchaseInvoice);
            detailsDto.Items = await _purchaseInvoiceItemService.GetItemsByInvoiceIdAsync(invoiceId);
            detailsDto.Attachments = await _attachmentService.GetAttachmentsByReferenceIdAsync(invoiceId);

            return detailsDto;
        }

    }
}
