using BL.Contracts.IMapper;
using BL.Contracts.Services.Product;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using Domains.Procedures.Product;
using Domains.Views.Product;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.GeneralModels.PaginationModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Product
{
    public class SpGetProductService : ISpGetProductService
    {
        private readonly IRepository<SpGetProduct> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRequestContextService _requestContext;

        public SpGetProductService(
            IRepository<SpGetProduct> baseRepository,
            IBaseMapper mapper,
            ILogger logger,
            IRequestContextService requestContext)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
            _requestContext = requestContext;
        }

        public async Task<PaginatedDataModel<SpGetProductDto>> GetPageAsync(ProductSearchDto searchModel)
        {
            // Validation
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));
            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);
            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Get OrganizationId from current context
            var organizationId = _requestContext.OrganizationId;

            // Build parameters list
            var parameters = new List<SqlParameter>();

            // Required parameters
            parameters.Add(new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier)
            {
                Value = organizationId
            });

            parameters.Add(new SqlParameter("@IsDeleted", SqlDbType.Bit)
            {
                Value = false
            });

            // Optional: Product Name
            if (!string.IsNullOrWhiteSpace(searchModel.ProductName))
            {
                parameters.Add(new SqlParameter("@ProductName", SqlDbType.NVarChar, 255)
                {
                    Value = searchModel.ProductName.Trim()
                });
            }
            else
            {
                parameters.Add(new SqlParameter("@ProductName", SqlDbType.NVarChar, 255)
                {
                    Value = DBNull.Value
                });
            }

            // Optional: Barcode
            if (!string.IsNullOrWhiteSpace(searchModel.Barcode))
            {
                parameters.Add(new SqlParameter("@Barcode", SqlDbType.NVarChar, 255)
                {
                    Value = searchModel.Barcode.Trim()
                });
            }
            else
            {
                parameters.Add(new SqlParameter("@Barcode", SqlDbType.NVarChar, 255)
                {
                    Value = DBNull.Value
                });
            }

            // Optional: Category
            if (searchModel.CategoryId.HasValue && searchModel.CategoryId.Value != Guid.Empty)
            {
                parameters.Add(new SqlParameter("@CategoryId", SqlDbType.UniqueIdentifier)
                {
                    Value = searchModel.CategoryId.Value
                });
            }
            else
            {
                parameters.Add(new SqlParameter("@CategoryId", SqlDbType.UniqueIdentifier)
                {
                    Value = DBNull.Value
                });
            }

            // Optional: Unit
            if (searchModel.UnitId.HasValue && searchModel.UnitId.Value != Guid.Empty)
            {
                parameters.Add(new SqlParameter("@UnitId", SqlDbType.UniqueIdentifier)
                {
                    Value = searchModel.UnitId.Value
                });
            }
            else
            {
                parameters.Add(new SqlParameter("@UnitId", SqlDbType.UniqueIdentifier)
                {
                    Value = DBNull.Value
                });
            }

            // Execute stored procedure with pagination
            var products = await _baseRepository.ExecuteStoredProcedureWithPaginationAsync(
                storedProcedureName: "SpGetProducts",
                pageNumber: searchModel.PageNumber,
                pageSize: searchModel.PageSize,
                parameters: parameters.ToArray()
            );

            // Map to DTOs (if needed - depends on your SP return type)
            var productsDtos = _mapper.MapList<SpGetProduct, SpGetProductDto>(products.Items);

            return new PaginatedDataModel<SpGetProductDto>(
                productsDtos,
                products.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize
            );
        }
    }
}
