using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Product;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Entities.Product;
using Domains.Views.Product;
using Resources;
using Serilog;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Product
{
    public class VwProductService : IVwProductService
    {
        private readonly IRepository<VwProduct> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwProductService(
            IRepository<VwProduct> baseRepository,
            IBaseMapper mapper,
            ILogger logger)          
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<PaginatedDataModel<VwProductDto>> GetPageAsync(ProductSearchDto searchModel, Guid organizationId)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<VwProduct, bool>> filter = x => x.OrganizationId == organizationId && x.IsDeleted == false;

            // Search specifically in ProductName field
            if (!string.IsNullOrWhiteSpace(searchModel.ProductName))
            {
                var productNameTerm = searchModel.ProductName.Trim().ToLower();
                filter = filter.And(x => x.ProductName != null && x.ProductName.ToLower().Contains(productNameTerm));
            }

            // Search specifically in BarCode field
            if (!string.IsNullOrWhiteSpace(searchModel.Barcode))
            {
                var barcodeTerm = searchModel.Barcode.Trim().ToLower();
                filter = filter.And(x => x.BarCode != null && x.BarCode.ToLower().Contains(barcodeTerm));
            }

            // Other filters
            if (searchModel.CategoryId.HasValue)
            {
                filter = filter.And(x => x.CategoryId == searchModel.CategoryId.Value);
            }

            if (searchModel.UnitId.HasValue)
            {
                filter = filter.And(x => x.UnitId == searchModel.UnitId.Value);
            }

            if (searchModel.IsService.HasValue)
            {
                filter = filter.And(x => x.IsService == searchModel.IsService.Value);
            }

            if (searchModel.ShowLowStock.HasValue)
            {
                filter = filter.And(x => x.TotalAvailableQuantity <= x.ReorderPoint && x.IsService == false);
            }

            var products = await _baseRepository.GetPageAsync(
                searchModel.PageNumber,
                searchModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

            var productsDtos = _mapper.MapList<VwProduct, VwProductDto>(products.Items);

            return new PaginatedDataModel<VwProductDto>(
                productsDtos,
                products.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize);
        }

        public async Task<PaginatedDataWithExtras<VwProductDto, ProductTabCounts>> GetPageWithExtrasAsync(
            ProductSearchDto searchModel,
            Guid organizationId)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities (without IsService so we can reuse it for counts)
            Expression<Func<VwProduct, bool>> baseFilter = x => x.OrganizationId == organizationId && x.IsDeleted == false;

            // Search specifically in ProductName field
            if (!string.IsNullOrWhiteSpace(searchModel.ProductName))
            {
                var productNameTerm = searchModel.ProductName.Trim().ToLower();
                baseFilter = baseFilter.And(x => x.ProductName != null && x.ProductName.ToLower().Contains(productNameTerm));
            }

            // Search specifically in BarCode field
            if (!string.IsNullOrWhiteSpace(searchModel.Barcode))
            {
                var barcodeTerm = searchModel.Barcode.Trim().ToLower();
                baseFilter = baseFilter.And(x => x.BarCode != null && x.BarCode.ToLower().Contains(barcodeTerm));
            }

            // Other filters
            if (searchModel.CategoryId.HasValue)
            {
                baseFilter = baseFilter.And(x => x.CategoryId == searchModel.CategoryId.Value);
            }

            if (searchModel.UnitId.HasValue)
            {
                baseFilter = baseFilter.And(x => x.UnitId == searchModel.UnitId.Value);
            }

            if (searchModel.ShowLowStock.HasValue)
            {
                baseFilter = baseFilter.And(x => x.TotalAvailableQuantity <= x.ReorderPoint && x.IsService == false);
            }

            // Filter used for the current page (optionally constrained by IsService)
            Expression<Func<VwProduct, bool>> pageFilter = baseFilter;
            if (searchModel.IsService.HasValue)
            {
                pageFilter = pageFilter.And(x => x.IsService == searchModel.IsService.Value);
            }

            var products = await _baseRepository.GetPageAsync(
                searchModel.PageNumber,
                searchModel.PageSize,
                pageFilter,
                orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

            var productsDtos = _mapper.MapList<VwProduct, VwProductDto>(products.Items);

            // Compute counts for all/products/services using the shared base filter
            //var allCount = await _baseRepository.CountAsync(baseFilter);
            var productsCount = await _baseRepository.CountAsync(baseFilter.And(x => x.IsService == false));
            var servicesCount = await _baseRepository.CountAsync(baseFilter.And(x => x.IsService == true));

            var extras = new ProductTabCounts
            {
                All = productsCount + servicesCount,
                Products = productsCount,
                Services = servicesCount
            };

            return new PaginatedDataWithExtras<VwProductDto, ProductTabCounts>(
                productsDtos,
                products.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize,
                extras);
        }


        public async Task<IEnumerable<VwProductDto>> GetAllAsync(Guid OrganizationId)
        {
            try
            {
                if (OrganizationId == Guid.Empty) throw new ArgumentException(ValidationResources.ValueCannotBeNullOrEmpty, nameof(OrganizationId));

                var entities = await _baseRepository.GetAsync(a => a.OrganizationId == OrganizationId);
                var dtos = _mapper.MapList<VwProduct, VwProductDto>(entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Products);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Products), ex);
            }
        }

        public async Task<VwProductDto> FindByIdAsync(Guid productId)
        {
            var product = await _baseRepository.FindAsync(p => p.ProductId == productId && p.IsDeleted == false);
            return _mapper.MapModel<VwProduct, VwProductDto>(product);
        }
    }
}
