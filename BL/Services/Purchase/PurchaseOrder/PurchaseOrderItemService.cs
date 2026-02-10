using BL.Contracts.IMapper;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Purchase.PurchaseOrder;
using Serilog;
using Shared.DTOs.Purchase.PurchaseOrder;

namespace BL.Services.Purchase.PurchaseOrder
{

    public class PurchaseOrderItemService : BaseService<TbPurchaseOrderItem, PurchaseOrderItemDto>, IPurchaseOrderItemService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITableRepository<TbPurchaseOrderItem> _baseRepository;


        public PurchaseOrderItemService(
            ILogger logger,
            IBaseMapper mapper,
            ITableRepository<TbPurchaseOrderItem> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
        }

        public async Task<List<PurchaseOrderItemDto>> GetItemsByPurchaseOrderIdAsync(Guid purchaseOrderId)
        {
            try
            {
                var items = await _baseRepository.GetAsync(x => x.OrderId == purchaseOrderId);
                var dtos = _mapper.MapList<TbPurchaseOrderItem, PurchaseOrderItemDto>(items).ToList();
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetItemsByPurchaseOrderIdAsync: ", ex.Message);
                throw;
            }

        }
    }
}
