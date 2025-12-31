using BL.Contracts.IMapper;
using BL.Contracts.Services.SupplierPaymentVoucher;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Views.Inventory.InventoryCount;
using Domains.Views.Product;
using Domains.Views.SupplierPaymentVoucher;
using Resources;
using Serilog;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Inventory.SearchDto;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.SupplierPaymentVoucher
{
    public class VwSupplierPaymentService : IVwSupplierPaymentService
    {
        private readonly IRepository<VwSupplierPayment> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwSupplierPaymentService(
            IRepository<VwSupplierPayment> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedDataModel<VwSupplierPaymentDto>> GetPageAsync(SupplierPaymentSearchDto searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<VwSupplierPayment, bool>> filter = x => x.IsDeleted == false;

            // Search specifically in ProductName field




            // Other filters

            if (searchModel.SupplierId.HasValue)
            {
                filter = filter.And(x => x.SupplierId == searchModel.SupplierId.Value);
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

            var dtos = _mapper.MapList<VwSupplierPayment, VwSupplierPaymentDto>(transactions.Items);


            return new PaginatedDataModel<VwSupplierPaymentDto>(
                dtos,
                transactions.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize);
        }
    }
}
