using BL.Contracts.IMapper;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Supplier;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Views.Customer;
using Domains.Views.Supplier;
using Resources;
using Serilog;
using Shared.DTOs.Customer;
using Shared.DTOs.Customer.SearchDto;
using Shared.DTOs.Supplier;
using Shared.DTOs.Supplier.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Supplier
{

    public class VwSupplierWithBalanceService : IVwSupplierWithBalanceService
    {

        private readonly IRepository<VwSupplierWithBalance> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwSupplierWithBalanceService(
            IRepository<VwSupplierWithBalance> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedDataModel<VwSupplierWithBalanceDto>> GetPageAsync(SupplierSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            var searchModel = criteriaModel as SupplierSearchDto;

            Expression<Func<VwSupplierWithBalance, bool>> filter = x => x.IsDeleted == false;

            if (searchModel != null)
            {
                if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
                {
                    var term = searchModel.SearchTerm.Trim().ToLower();
                    filter = filter.And(x =>
                        (x.Name != null && x.Name.ToLower().Contains(term)));
                }
            }

            var result = await _baseRepository.GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.CreatedDateUtc));

            var dtos = _mapper.MapList<VwSupplierWithBalance, VwSupplierWithBalanceDto>(result.Items);

            return new PaginatedDataModel<VwSupplierWithBalanceDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }
    }
}
