using BL.Contracts.IMapper;
using BL.Contracts.Services.SupplierPaymentVoucher;
using DAL.Contracts.Repositories;
using Domains.Views.Product;
using Domains.Views.SupplierPaymentVoucher;
using Serilog;
using Shared.DTOs.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.SupplierPaymentVoucher
{
    public class VwSupplierPaymentDetailService : IVwSupplierPaymentDetailService
    {
        private readonly IRepository<VwSupplierPaymentDetail> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwSupplierPaymentDetailService(
            IRepository<VwSupplierPaymentDetail> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<IEnumerable<VwSupplierPaymentDetailDto>> GetByVoucherIdAsync(Guid voucherId)
        {
            try
            {
                var entities = await _baseRepository.GetAsync(a => a.VoucherId == voucherId && a.IsDeleted == false);
                return _mapper.MapList<VwSupplierPaymentDetail, VwSupplierPaymentDetailDto>(entities);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<VwSupplierPaymentDetailDto>> GetByPurchaseInvoiceIdAsync(Guid purchaseInvoiceId)
        {
            try
            {
                var entities = await _baseRepository.GetAsync(a => a.PurchaseInvoiceId == purchaseInvoiceId && a.IsDeleted == false);
                return _mapper.MapList<VwSupplierPaymentDetail, VwSupplierPaymentDetailDto>(entities);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error in GetByPurchaseInvoiceIdAsync: {purchaseInvoiceId}");
                throw;
            }
        }
    }
}
