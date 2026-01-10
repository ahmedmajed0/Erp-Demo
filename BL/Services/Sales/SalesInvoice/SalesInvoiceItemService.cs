using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Sales.SalesInvoice;
using Serilog;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Sales.SalesInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Sales.SalesInvoice
{
    public class SalesInvoiceItemService : BaseService<TbSalesInvoiceItem, SalesInvoiceItemDto>, ISalesInvoiceItemService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IClientService _clientService;
        private readonly IOrganizationService _organizationService;
        private readonly ITableRepository<TbSalesInvoiceItem> _baseRepository;


        public SalesInvoiceItemService(
            ILogger logger,
            IBaseMapper mapper,
            IClientService clientService,
            IOrganizationService organizationService,
            ITableRepository<TbSalesInvoiceItem> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _clientService = clientService;
            _baseRepository = baseRepository;
            _organizationService = organizationService;
        }

        public async Task<List<SalesInvoiceItemDto>> GetItemsBySalesInvoiceIdAsync(Guid salesInvoiceId)
        {
            try
            {
                var items = await _baseRepository.GetAsync(x => x.SalesInvoiceId == salesInvoiceId);
                var dtos = _mapper.MapList<TbSalesInvoiceItem, SalesInvoiceItemDto>(items).ToList();
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetItemsBySalesInvoiceIdAsync: ", ex.Message);
                throw;
            }

        }
    }
}
