using BL.Contracts.IMapper;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Sales.SalesReturn;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Views.Customer;
using Domains.Views.Sales.SalesReturn;
using Resources;
using Serilog;
using Shared.DTOs.Customer;
using Shared.DTOs.Customer.SearchDto;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.Sales.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Customer
{

    public class VwCustomersWithBalanceService : IVwCustomersWithBalanceService
    {

        private readonly IRepository<VwCustomersWithBalance> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwCustomersWithBalanceService(
            IRepository<VwCustomersWithBalance> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedDataModel<VwCustomersWithBalanceDto>> GetPageAsync(CustomerSearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            var searchModel = criteriaModel as CustomerSearchDto;

            Expression<Func<VwCustomersWithBalance, bool>> filter = x => x.IsDeleted == false;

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

            var dtos = _mapper.MapList<VwCustomersWithBalance, VwCustomersWithBalanceDto>(result.Items);

            return new PaginatedDataModel<VwCustomersWithBalanceDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }
    }
}
