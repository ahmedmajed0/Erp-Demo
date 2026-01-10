using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Sales.SalesReturn;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesReturn;
using Serilog;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Sales.SalesReturn
{
    public class SalesReturnItemService : BaseService<TbSalesReturnItem, SalesReturnItemDto>, ISalesReturnItemService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IClientService _clientService;
        private readonly IOrganizationService _organizationService;
        private readonly ITableRepository<TbSalesReturnItem> _baseRepository;


        public SalesReturnItemService(
            ILogger logger,
            IBaseMapper mapper,
            IClientService clientService,
            IOrganizationService organizationService,
            ITableRepository<TbSalesReturnItem> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _clientService = clientService;
            _baseRepository = baseRepository;
            _organizationService = organizationService;
        }

        public async Task<List<SalesReturnItemDto>> GetItemsByReturnIdAsync(Guid salesReturnId)
        {
            try
            {
                var items = await _baseRepository.GetAsync(x => x.SalesReturnId == salesReturnId);
                var dtos = _mapper.MapList<TbSalesReturnItem, SalesReturnItemDto>(items).ToList();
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
