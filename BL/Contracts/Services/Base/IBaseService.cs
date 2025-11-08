namespace BL.Contracts.Services.Base
{
    public interface IBaseService<TS, TD>
    {
        Task<IEnumerable<TD>> GetAllAsync();
        Task<TD> FindByIdAsync(Guid Id);
        Task<bool> SaveAsync(TD entity, Guid userId);
        Task<bool> CreateAsync(TD entity, Guid creatorId);
        Task<bool> UpdateAsync(TD entity, Guid updaterId);
        Task<bool> DeleteAsync(Guid id, Guid userId);
    }
}
