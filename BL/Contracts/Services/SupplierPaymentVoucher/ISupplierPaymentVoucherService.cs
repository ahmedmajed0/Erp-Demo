using BL.Contracts.Services.Base;
using Domains.Entities.SupplierPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.SupplierPaymentVoucher
{
    public interface ISupplierPaymentVoucherService : IBaseService<TbSupplierPaymentVoucher, SupplierPaymentVoucherDto>
    {
        new Task<OperationResult> CreateAsync(SupplierPaymentVoucherDto dto);
        Task<string> GenerateNextReferenceCodeAsync(string? customPrefix = null);
    }
}
