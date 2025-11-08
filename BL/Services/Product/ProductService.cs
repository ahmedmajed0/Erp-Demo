using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Product;
using BL.Services.Base;
using Common.Enumerations.Inventory;
using DAL.Contracts.Repositories;
using DAL.Contracts.UnitOfWork;
using DAL.Models;
using Domains.Entities.Inventory;
using Domains.Entities.Product;
using Domains.Entities.Warehouse;
using Resources;
using Serilog;
using Shared.DTOs.Inventory;
using Shared.DTOs.Product;
using Shared.DTOs.Warehouse;
using Shared.GeneralModels.ResultModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Product
{
    public class ProductService : BaseService<TbProduct, ProductDto>, IProductService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IClientService _clientService;
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(
            ILogger logger,
            IBaseMapper mapper,
            IClientService clientService,
            IUnitOfWork unitOfWork)
            : base(unitOfWork.TableRepository<TbProduct>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _clientService = clientService;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> SaveAsync(ProductDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {

                dto.OrganizationId = organizationId;
                var entity = _mapper.MapModel<ProductDto, TbProduct>(dto);
                var result = await _unitOfWork.TableRepository<TbProduct>().SaveAsync(entity, userId);
                return result.Success;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Product);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Product), ex);
            }
        }

        public async Task<OperationResult> CreateAsync(ProductFormDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                dto.Product.OrganizationId = organizationId;

                var productEntity = _mapper.MapModel<ProductDto, TbProduct>(dto.Product);
                var productResult = await _unitOfWork.TableRepository<TbProduct>().CreateAsync(productEntity, userId);

                foreach (var inventory in dto.Inventories)
                {
                    inventory.ProductId = productResult.Id;
                    inventory.OrganizationId = organizationId;
                    inventory.AvailableQuantity = inventory.OpeningBalance;
                }

                var inventoryEntities = _mapper.MapList<InventoryDto, TbInventory>(dto.Inventories);
                await _unitOfWork.TableRepository<TbInventory>().AddRangeAsync(inventoryEntities, userId);


                List<TbInventoryTransaction> transactions = new List<TbInventoryTransaction>();
                foreach(var inventory in inventoryEntities)
                {
                    var transaction = new TbInventoryTransaction 
                    { 
                        ProductId = productResult.Id,
                        WarehouseId = inventory.WarehouseId,
                        Quantity = inventory.OpeningBalance,
                        RunningBalance = inventory.OpeningBalance,
                        Type = TransactionType.OpeneingBalance,  
                        ReferenceCode = "TRN-1"
                    };

                    transactions.Add(transaction);
                }
                await _unitOfWork.TableRepository<TbInventoryTransaction>().AddRangeAsync(transactions, userId);

                await _unitOfWork.CommitAsync();

                return new OperationResult { 
                    Success = true ,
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


        public async Task<OperationResult> UpdateAsync(ProductFormDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var productEntity = _mapper.MapModel<ProductDto, TbProduct>(dto.Product);
                var productResult = await _unitOfWork.TableRepository<TbProduct>().UpdateAsync(productEntity, userId);

                // check if he removed inventory to remove it from db
                var dbInventories = await _unitOfWork.TableRepository<TbInventory>().GetAsync(i => i.ProductId == dto.Product.Id);
                foreach (var dbInventory in dbInventories)
                {
                    var inventoryToDelete = dto.Inventories.FirstOrDefault(i => i.Id == dbInventory.Id);
                    if (inventoryToDelete == null)
                    {
                        await _unitOfWork.TableRepository<TbInventory>().UpdateCurrentStateAsync(dbInventory.Id, userId);
                    }
                }

                // check if he update inventoy data
                foreach (var inventory in dto.Inventories)
                {
                    var inventoryToUpdate = dbInventories.FirstOrDefault(i => i.Id == inventory.Id);
                    if (inventoryToUpdate == null)
                    {
                        inventory.ProductId = productResult.Id;
                        inventory.OrganizationId = organizationId;
                        var inventoryEntity = _mapper.MapModel<InventoryDto, TbInventory>(inventory);

                        await _unitOfWork.TableRepository<TbInventory>().CreateAsync(inventoryEntity, userId);
                    }
                    else
                    {
                        if(inventoryToUpdate.OpeningBalance != inventory.OpeningBalance)
                        {
                            inventoryToUpdate.AvailableQuantity = inventoryToUpdate.AvailableQuantity - inventoryToUpdate.OpeningBalance + inventory.OpeningBalance; // remove old opening balance and add the new one
                            await _unitOfWork.TableRepository<TbInventory>().UpdateAsync(inventoryToUpdate, userId);
                        }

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


        public async Task<IEnumerable<ProductDto>> GetAllAsync(Guid organizationId)
        {
            try
            {
                if (organizationId == Guid.Empty) throw new ArgumentException(ValidationResources.ValueCannotBeNullOrEmpty, nameof(organizationId));

                var entities = await _unitOfWork.TableRepository<TbProduct>().GetAsync(a => a.OrganizationId == organizationId);
                var dtos = _mapper.MapList<TbProduct, ProductDto>(entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Products);
                throw new Exception(string.Format(ValidationResources.GetAllError, ErpResources.Products), ex);
            }
        }
    }
}
