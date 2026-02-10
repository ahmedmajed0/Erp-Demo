using Shared.DTOs.SupplierPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.SupplierPaymentVoucher
{
    public interface IVwSupplierPaymentService
    {
        Task<PaginatedDataModel<VwSupplierPaymentDto>> GetPageAsync(SupplierPaymentSearchDto searchModel);
    }
}
