using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Serilog;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
