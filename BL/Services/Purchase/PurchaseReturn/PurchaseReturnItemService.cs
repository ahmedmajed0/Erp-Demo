using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Purchase.PurchaseReturn;
using Serilog;
using Shared.DTOs.Purchase.PurchaseReturn;

namespace BL.Services.Purchase.PurchaseReturn
{
    public class PurchaseReturnItemService : BaseService<TbPurchaseReturnItem, PurchaseReturnItemDto>, IPurchaseReturnItemService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IClientService _clientService;
        private readonly IOrganizationService _organizationService;
        private readonly ITableRepository<TbPurchaseReturnItem> _baseRepository;


        public PurchaseReturnItemService(
            ILogger logger,
            IBaseMapper mapper,
            IClientService clientService,
            IOrganizationService organizationService,
            ITableRepository<TbPurchaseReturnItem> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _clientService = clientService;
            _baseRepository = baseRepository;
            _organizationService = organizationService;
        }

        public async Task<List<PurchaseReturnItemDto>> GetItemsByReturnIdAsync(Guid purchaseReturnId)
        {
            try
            {
                var items = await _baseRepository.GetAsync(x => x.PurchaseReturnId == purchaseReturnId);
                var dtos = _mapper.MapList<TbPurchaseReturnItem, PurchaseReturnItemDto>(items).ToList();
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetItemsByReturnIdAsync: ", ex.Message);
                throw;
            }

        }
    }
}
