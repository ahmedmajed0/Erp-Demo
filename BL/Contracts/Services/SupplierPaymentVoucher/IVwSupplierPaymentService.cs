using DAL.Models;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.SupplierPaymentVoucher
{
    public interface IVwSupplierPaymentService
    {
        Task<PaginatedDataModel<VwSupplierPaymentDto>> GetPageAsync(SupplierPaymentSearchDto searchModel);
    }
}
