using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Product;
using BL.Services.Base;
using Common.Enumerations.Inventory;
using DAL.Contracts.UnitOfWork;
using DocumentFormat.OpenXml.Bibliography;
using Domains.Entities.Inventory;
using Domains.Entities.Product;
using Domains.Views.Product;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.OpeningBalance.Product;
using Shared.DTOs.Inventory;
using Shared.DTOs.Product;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Product
{
    public class ProductService : BaseService<TbProduct, ProductDto>, IProductService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IClientService _clientService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOpeningBalanceService _openingBalanceService;

        public ProductService(
            ILogger logger,
            IBaseMapper mapper,
            IClientService clientService,
            IUnitOfWork unitOfWork,
            IOpeningBalanceService openingBalanceService)
            : base(unitOfWork.TableRepository<TbProduct>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _clientService = clientService;
            _unitOfWork = unitOfWork;
            _openingBalanceService = openingBalanceService;
        }

        public async Task<OperationResult> CreateAsync(ProductFormDto dto)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            dto.ProductOpeningBalances = dto.ProductOpeningBalances.Where(p => p.Amount > 0 && p.UnitCost > 0).ToList();

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var productEntity = _mapper.MapModel<ProductDto, TbProduct>(dto.Product);
                var productResult = await _unitOfWork.TableRepository<TbProduct>().CreateAsync(productEntity);

                if(dto.ProductOpeningBalances.Count > 0)
                {
                    //Add Opening balance to client account
                    var request = new ProductOpeningBalancesRequestDto
                    {
                        TransactionDate = DateTime.Now,
                        Items = dto.ProductOpeningBalances
                    };

                    var openingBalanceResult = await _openingBalanceService.AddProductsOpeningBalancesAsync(request);
                    if (!openingBalanceResult.Success)
                    {
                        _unitOfWork.Rollback();
                        return OperationResult.FailureResult(openingBalanceResult.Message);
                    }
                }

                await _unitOfWork.CommitAsync();

                return new OperationResult
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.SavedSuccessfully,
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, ErpResources.Product);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Product), ex);
            }
        }

        public async Task<OperationResult> UpdateAsync(ProductFormDto dto)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var productEntity = _mapper.MapModel<ProductDto, TbProduct>(dto.Product);
                var productResult = await _unitOfWork.TableRepository<TbProduct>().UpdateAsync(productEntity);

                await _unitOfWork.CommitAsync();

                return new OperationResult
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.SavedSuccessfully,
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, ErpResources.Product);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Product), ex);
            }
        }


        public async Task<IEnumerable<VwProductDto>> GetProductsForSelectionAsync()
        {
            try
            {
                var productsEntities = await _unitOfWork.Repository<VwProduct>().GetAsync(a => a.IsDeleted == false);
                return _mapper.MapList<VwProduct, VwProductDto>(productsEntities);

            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
