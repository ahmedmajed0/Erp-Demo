using BL.Contracts.IMapper;
using BL.Contracts.Services.CustomerPaymentVoucher;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Views.CustomerPaymentVoucher;
using Domains.Views.SupplierPaymentVoucher;
using Resources;
using Serilog;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.CustomerPaymentVoucher.SearchDto;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.CustomerPaymentVoucher
{
    public class VwCustomerPaymentService : IVwCustomerPaymentService
    {
        private readonly IRepository<VwCustomerPayment> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwCustomerPaymentService(
            IRepository<VwCustomerPayment> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedDataModel<VwCustomerPaymentDto>> GetPageAsync(CustomerPaymentSearchDto searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<VwCustomerPayment, bool>> filter = x => x.IsDeleted == false;

            // Search specifically in ProductName field




            // Other filters
            // Search specifically in ProductName field
            if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
            {
                var productNameTerm = searchModel.SearchTerm.Trim().ToLower();
                filter = filter.And(x => x.CustomerName != null && x.CustomerName.ToLower().Contains(productNameTerm));
            }

            if (searchModel.CustomerId.HasValue)
            {
                filter = filter.And(x => x.CustomerId == searchModel.CustomerId.Value);
            }

            if (searchModel.AccountId.HasValue)
            {
                filter = filter.And(x => x.AccountId == searchModel.AccountId.Value);
            }


            //if (searchModel.Type != null)
            //{
            //    filter = filter.And(x => x.Type == searchModel.Type);
            //}

            if (searchModel.MinAmount.HasValue)
            {
                filter = filter.And(x => x.TotalAmount >= searchModel.MinAmount);
            }
            if (searchModel.MaxAmount.HasValue)
            {
                filter = filter.And(x => x.TotalAmount <= searchModel.MaxAmount);
            }



            if (searchModel.StartDate.HasValue)
            {
                var dateFrom = searchModel.StartDate.Value.Date; // start of day
                filter = filter.And(x => x.PaymentDate >= dateFrom);
            }
            if (searchModel.EndDate.HasValue)
            {
                var dateTo = searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1); // end of day
                filter = filter.And(x => x.PaymentDate <= dateTo);
            }


            var transactions = await _baseRepository.GetPageAsync(
                searchModel.PageNumber,
                searchModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.PaymentDate));

            var dtos = _mapper.MapList<VwCustomerPayment, VwCustomerPaymentDto>(transactions.Items);


            return new PaginatedDataModel<VwCustomerPaymentDto>(
                dtos,
                transactions.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize);
        }
    }
}
