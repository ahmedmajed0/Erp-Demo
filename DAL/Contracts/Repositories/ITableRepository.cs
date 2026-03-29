using DAL.ResultModels;
using Domains.Entities.Base;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DAL.Contracts.Repositories
{
    public interface ITableRepository<T> : IRepository<T> where T : BaseEntity
    {
        Task<T> FindByIdAsync(Guid id);
        Task<SaveResult> SaveAsync(T model);
        Task<SaveResult> CreateAsync(T model);
        Task<SaveResult> UpdateAsync(T model);
        Task<bool> DeleteAsync(Guid entityId, bool newValue = true);
        Task<bool> HardDeleteAsync(Guid id);
        Task<bool> AddRangeAsync(IEnumerable<T> entities);
        Task<bool> BulkSoftDeleteAsync(IEnumerable<Guid> ids);
        Task<bool> SaveChangeAsync();
    }
}
