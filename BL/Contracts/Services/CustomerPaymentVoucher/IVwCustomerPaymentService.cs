using DAL.Models;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.CustomerPaymentVoucher.SearchDto;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.CustomerPaymentVoucher
{
    public interface IVwCustomerPaymentService
    {
        Task<PaginatedDataModel<VwCustomerPaymentDto>> GetPageAsync(CustomerPaymentSearchDto searchModel);
    }
}
