using BL.Contracts.Services.Base;
using Domains.Entities.Organization;
using Shared.DTOs.Organization;
using Shared.DTOs.Tax;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Organization
{
    public interface IOrganizationAccountingSettingService :  IBaseService<TbOrganizationAccountingSetting, OrganizationAccountingSettingDto>
    {
        Task<OrganizationAccountingSettingDto> GetOrganizationAccountingSettingsAsync();
        new Task<OperationResult> SaveAsync(OrganizationAccountingSettingDto dto);
    }
}
