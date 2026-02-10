namespace BL.Contracts.GeneralService.UserManagement
{
    public interface IAuthRedirectService
    {
        Task<string> GetRedirectUrlAsync(Guid userId);
    }
}
