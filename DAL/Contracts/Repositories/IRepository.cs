using Microsoft.Data.SqlClient;
using Shared.GeneralModels.PaginationModels;
using System.Linq.Expressions;

namespace DAL.Contracts.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>> predicate = null);
        Task<IEnumerable<T>> GetAsync(
            Expression<Func<T, bool>> predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            int? take = null,
            string includeProperties = "",
            params Expression<Func<T, object>>[] thenIncludeProperties);
        Task<PaginatedDataModel<T>> GetPageAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null);
        Task<T> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> FindAsyncNoTracking(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Finds single entity with includes
        /// </summary>
        Task<T> FindWithIncludeAsync(
            Expression<Func<T, bool>> predicate,
            params Expression<Func<T, object>>[] includes);

        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
        Task<bool> IsExistsAsync<TValue>(string key, TValue value);
        Task<List<T>> ExecuteStoredProcedureAsync(string storedProcedureName, params SqlParameter[] parameters);
        Task<PaginatedDataModel<T>> ExecuteStoredProcedureWithPaginationAsync(
        string storedProcedureName,
        int pageNumber = 1,
        int pageSize = 10,
        params SqlParameter[] parameters);
        Task<TResult> ExecuteScalarSqlFunctionAsync<TResult>(string sqlFunctionQuery, params object[] parameters);
        Task<TResult> ExecuteScalarRawSqlAsync<TResult>(string sqlQuery, params object[] parameters);

        /// <summary>
        /// Executes raw SQL command and returns affected rows count
        /// </summary>
        Task<int> ExecuteSqlRawAsync(string sqlCommand, params object[] parameters);
    }
}
