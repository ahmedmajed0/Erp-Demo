using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Tax;
using Serilog;
using Shared.DTOs.Purchase.PurchaseInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseInvoice
{
    public class PurchaseInvoiceItemService : BaseService<TbPurchaseInvoiceItem, PurchaseInvoiceItemDto>, IPurchaseInvoiceItemService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IClientService _clientService;
        private readonly IOrganizationService _organizationService;
        private readonly ITableRepository<TbPurchaseInvoiceItem> _baseRepository;


        public PurchaseInvoiceItemService(
            ILogger logger,
            IBaseMapper mapper,
            IClientService clientService,
            IOrganizationService organizationService,
            ITableRepository<TbPurchaseInvoiceItem> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _clientService = clientService;
            _baseRepository = baseRepository;
            _organizationService = organizationService;
        }

        public async Task<List<PurchaseInvoiceItemDto>> GetItemsByInvoiceIdAsync(Guid purchaseInvoiceId)
        {
            try
            {
                var items = await _baseRepository.GetAsync(x => x.InvoiceId == purchaseInvoiceId);
                var dtos = _mapper.MapList<TbPurchaseInvoiceItem, PurchaseInvoiceItemDto>(items).ToList();
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetItemsByInvoiceIdAsync: ", ex.Message);
                throw;
            }

        }   
    }
}
