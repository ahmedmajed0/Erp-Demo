namespace BL.Contracts.Services.Base
{
    public interface IBaseService<TS, TD>
    {
        Task<IEnumerable<TD>> GetAllAsync();
        Task<TD> FindByIdAsync(Guid Id);
        Task<bool> SaveAsync(TD entity);
        Task<bool> CreateAsync(TD entity);
        Task<bool> UpdateAsync(TD entity);
        Task<bool> DeleteAsync(Guid id);
    }
}
