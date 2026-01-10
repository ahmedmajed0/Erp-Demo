using BL.Contracts.IMapper;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.Sales.SalesQuote;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Sales.SalesQuote;
using Serilog;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Sales.SalesQuote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Sales.SalesQuote
{
    public class SalesQuoteItemService : BaseService<TbSalesQuoteItem, SalesQuoteItemDto>, ISalesQuoteItemService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITableRepository<TbSalesQuoteItem> _baseRepository;


        public SalesQuoteItemService(
            ILogger logger,
            IBaseMapper mapper,
            ITableRepository<TbSalesQuoteItem> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
        }

        public async Task<List<SalesQuoteItemDto>> GetItemsBySalesQuoteIdAsync(Guid salesQuoteId)
        {
            try
            {
                var items = await _baseRepository.GetAsync(x => x.SalesQuoteId == salesQuoteId);
                var dtos = _mapper.MapList<TbSalesQuoteItem, SalesQuoteItemDto>(items).ToList();
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetItemsBySalesQuoteIdAsync: ", ex.Message);
                throw;
            }

        }
    }
}
