using BL.Contracts.IMapper;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Sales.SalesReturn;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Entities.Sales.SalesReturn;
using Domains.Views.Purchase.PurchaseReturn;
using Domains.Views.Sales.SalesReturn;
using Resources;
using Serilog;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.SearchDto;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.Sales.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Sales.SalesReturn
{
    public class VwSalesReturnService : IVwSalesReturnService
    {

        private readonly IRepository<VwSalesReturn> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwSalesReturnService(
            IRepository<VwSalesReturn> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedDataModel<VwSalesReturnDto>> GetPageAsync(SalesSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            var searchModel = criteriaModel as SalesSearchDto;

            Expression<Func<VwSalesReturn, bool>> filter = x => x.IsDeleted == false;

            if (searchModel != null)
            {

                if (searchModel.CustomerId.HasValue)
                {
                    filter = filter.And(x => x.CustomerId == searchModel.CustomerId.Value);
                }

                if (searchModel.WarehouseId.HasValue)
                {
                    filter = filter.And(x => x.WarehouseId == searchModel.WarehouseId.Value);
                }

                if (searchModel.ReturnStatus.HasValue)
                {
                    filter = filter.And(x => x.Status == searchModel.ReturnStatus.Value);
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
                        (x.CustomerName != null && x.CustomerName.ToLower().Contains(term)));
                }

                if (searchModel.StartDate.HasValue)
                {
                    var dateFromLocal = searchModel.StartDate.Value.Date;
                    filter = filter.And(x => x.ReturnDate >= dateFromLocal);
                }

                if (searchModel.EndDate.HasValue)
                {
                    var dateToLocal = searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                    filter = filter.And(x => x.ReturnDate <= dateToLocal);
                }
            }

            var result = await _baseRepository.GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.ReturnDate));

            var dtos = _mapper.MapList<VwSalesReturn, VwSalesReturnDto>(result.Items);

            return new PaginatedDataModel<VwSalesReturnDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }
    }
}
