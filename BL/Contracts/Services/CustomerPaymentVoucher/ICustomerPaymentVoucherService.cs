using BL.Contracts.Services.Base;
using Domains.Entities.CustomerPaymentVoucher;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.CustomerPaymentVoucher
{
    public interface ICustomerPaymentVoucherService : IBaseService<TbCustomerPaymentVoucher, CustomerPaymentVoucherDto>
    {
        new Task<OperationResult> CreateAsync(CustomerPaymentVoucherDto dto);
        Task<string> GenerateNextReferenceCodeAsync(string? customPrefix = null);
    }
}
