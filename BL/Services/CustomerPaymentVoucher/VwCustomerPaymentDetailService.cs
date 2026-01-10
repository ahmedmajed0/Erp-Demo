using BL.Contracts.IMapper;
using BL.Contracts.Services.CustomerPaymentVoucher;
using BL.Contracts.Services.SupplierPaymentVoucher;
using DAL.Contracts.Repositories;
using Domains.Views.CustomerPaymentVoucher;
using Domains.Views.SupplierPaymentVoucher;
using Serilog;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.CustomerPaymentVoucher
{
    public class VwCustomerPaymentDetailService : IVwCustomerPaymentDetailService
    {
        private readonly IRepository<VwCustomerPaymentDetail> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwCustomerPaymentDetailService(
            IRepository<VwCustomerPaymentDetail> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<IEnumerable<VwCustomerPaymentDetailDto>> GetByVoucherIdAsync(Guid voucherId)
        {
            try
            {
                var entities = await _baseRepository.GetAsync(a => a.VoucherId == voucherId && a.IsDeleted == false);
                return _mapper.MapList<VwCustomerPaymentDetail, VwCustomerPaymentDetailDto>(entities);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<VwCustomerPaymentDetailDto>> GetBySalesInvoiceIdAsync(Guid salesInvoiceId)
        {
            try
            {
                var entities = await _baseRepository.GetAsync(a => a.SalesInvoiceId == salesInvoiceId && a.IsDeleted == false);
                return _mapper.MapList<VwCustomerPaymentDetail, VwCustomerPaymentDetailDto>(entities);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error in GetBySalesInvoiceIdAsync: {salesInvoiceId}");
                throw;
            }
        }
    }
}
