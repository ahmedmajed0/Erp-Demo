using BL.Contracts.IMapper;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Views.Purchase.PurchaseOrder;
using Resources;
using Serilog;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.SearchDto;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseOrder
{
    public class VwPurchaseOrderService : IVwPurchaseOrderService
    {
        private readonly IRepository<VwPurchaseOrder> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwPurchaseOrderService(
            IRepository<VwPurchaseOrder> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedDataModel<VwPurchaseOrderDto>> GetPageAsync(PurchaseSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            var searchModel = criteriaModel as PurchaseSearchDto;

            Expression<Func<VwPurchaseOrder, bool>> filter = x => x.IsDeleted == false;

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

            var dtos = _mapper.MapList<VwPurchaseOrder, VwPurchaseOrderDto>(result.Items);

            return new PaginatedDataModel<VwPurchaseOrderDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }
    }
}
