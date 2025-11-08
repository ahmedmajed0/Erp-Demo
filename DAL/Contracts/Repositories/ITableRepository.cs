using DAL.ResultModels;
using Domains.Entities.Base;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DAL.Contracts.Repositories
{
    public interface ITableRepository<T> : IRepository<T> where T : BaseEntity
    {
        Task<T> FindByIdAsync(Guid id);
        Task<SaveResult> SaveAsync(T model, Guid userId);
        Task<SaveResult> CreateAsync(T model, Guid creatorId);
        Task<SaveResult> UpdateAsync(T model, Guid updaterId);
        Task<bool> UpdateCurrentStateAsync(Guid entityId, Guid updaterId, bool newValue = true);
        Task<bool> HardDeleteAsync(Guid id);
        Task<bool> AddRangeAsync(IEnumerable<T> entities, Guid userId);
        Task<bool> SaveChangeAsync();
    }
}
