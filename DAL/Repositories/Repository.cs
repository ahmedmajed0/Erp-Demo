using DAL.ApplicationContext;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using DAL.Exceptions;
using Domains.Contracts;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Shared.GeneralModels.PaginationModels;
using System.Linq.Expressions;

namespace DAL.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IRequestContextService _requestContext;
        private readonly ILogger _logger;

        protected DbSet<T> DbSet => _dbContext.Set<T>();

        public Repository(ApplicationDbContext dbContext, IRequestContextService requestContext, ILogger logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext), "Database context cannot be null.");
            _requestContext = requestContext ?? throw new ArgumentNullException(nameof(requestContext), "Request context cannot be null.");
            _logger = logger ?? throw new ArgumentNullException(nameof(logger), "Logger instance cannot be null.");
        }


        // this section for applying the organization filter only for the table implement this interface (IOrganizationScoped)
        private IQueryable<T> ApplyOrganizationFilter(IQueryable<T> query)
        {
            if (typeof(IOrganizationScoped).IsAssignableFrom(typeof(T)))
            {
                var orgId = _requestContext.OrganizationId;

                return query.Where(e => ((IOrganizationScoped)e).OrganizationId == orgId);
            }

            return query;
        }

        /// <summary>
        /// Finds single entity with type-safe includes
        /// </summary>
        public async Task<T> FindWithIncludeAsync(
            Expression<Func<T, bool>> predicate,
            params Expression<Func<T, object>>[] includes)
        {
            try
            {
                IQueryable<T> query = DbSet.AsNoTracking();

                // ✅ Apply type-safe includes
                if (includes != null && includes.Length > 0)
                {
                    foreach (var include in includes)
                    {
                        query = query.Include(include);
                    }
                }

                // Apply filter
                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply Organization Filter
                query = ApplyOrganizationFilter(query);

                return await query.FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                HandleException(nameof(FindWithIncludeAsync), "An error occurred while retrieving data.", $"Error occurred while finding entity of type {typeof(T).Name}.", ex);
                throw;
            }
        }

        /// <summary>
        /// Retrieves all entities.
        /// </summary>
        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            try
            {
                var query = DbSet.AsNoTracking();
                query = ApplyOrganizationFilter(query); //  Apply Organization filter
                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                HandleException(nameof(GetAllAsync), "An error occurred while retrieving data.", $"Error occurred while retrieving all entities of type {typeof(T).Name}.", ex);
                throw; // Rethrow the exception after logging
            }
        }

        /// <summary>
        /// Retrieves entities based on a predicate.
        /// </summary>
        public virtual async Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>> predicate = null)
        {
            try
            {
                IQueryable<T> query = DbSet.AsNoTracking();

                if (predicate != null)
                    query = query.Where(predicate);

                query = ApplyOrganizationFilter(query);

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                HandleException(nameof(GetAsync), "An error occurred while filtering data.", $"Error occurred while filtering entities of type {typeof(T).Name}.", ex);
                throw; // Rethrow the exception after logging
            }
        }


        /// <summary>
        /// Retrieves entities with optional filtering, ordering, and eager loading.
        /// </summary>
        public virtual async Task<IEnumerable<T>> GetAsync(
            Expression<Func<T, bool>> predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            int? take = null,
            string includeProperties = "",
            params Expression<Func<T, object>>[] thenIncludeProperties)
        {
            try
            {
                IQueryable<T> query = DbSet.AsNoTracking();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                if (!string.IsNullOrEmpty(includeProperties))
                {
                    foreach (var includeProperty in includeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    {
                        query = query.Include(includeProperty.Trim());
                    }

                    if (thenIncludeProperties.Length > 0)
                    {
                        foreach (var thenIncludeProperty in thenIncludeProperties)
                        {
                            query = query.Include(thenIncludeProperty);
                        }
                    }
                }

                //Apply Organization Filter
                query = ApplyOrganizationFilter(query);

                if (orderBy != null)
                {
                    query = orderBy(query);
                }

                if (take.HasValue && take.Value > 0)
                {
                    query = query.Take(take.Value);
                }

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                HandleException(nameof(GetAsync), "An error occurred while retrieving data with advanced options.", $"Error occurred while retrieving entities of type {typeof(T).Name} with advanced options.", ex);
                throw; // Rethrow the exception after logging
            }
        }



        /// <summary>
        /// Retrieves paginated data.
        /// </summary>
        public virtual async Task<PaginatedDataModel<T>> GetPageAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null)
        {
            try
            {
                IQueryable<T> query = DbSet.AsNoTracking();

                //Apply Organization Filter
                query = ApplyOrganizationFilter(query);

                // Apply the filter if it exists
                if (filter != null)
                {
                    query = query.Where(filter);
                }

                // Apply ordering if provided
                if (orderBy != null)
                {
                    query = orderBy(query);
                }

                // Get the total count before pagination
                //int totalCount = query.Count();

                int totalCount = await query.CountAsync();

                // Apply pagination
                query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);

                // Execute the query and return the paginated data
                var data = await query.ToListAsync();

                return new PaginatedDataModel<T>(data, totalCount, pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                throw new DataAccessException(
                    $"Error occurred in {nameof(GetPageAsync)} method for entity type {typeof(T).Name}.",
                    ex,
                    _logger
                );
            }
        }

        /// <summary>
        /// Finds the first entity matching the predicate.
        /// </summary>
        public virtual async Task<T> FindAsync(Expression<Func<T, bool>> predicate)
        {
            try
            {
                IQueryable<T> query = DbSet;

                if (predicate != null)
                    query = query.Where(predicate);

                query = ApplyOrganizationFilter(query); // Apply Organization Filter

                return await query.FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                HandleException(nameof(FindAsync), "An error occurred while finding an entity.", $"Error occurred while finding an entity of type {typeof(T).Name}.", ex);
                throw; // Rethrow the exception after logging
            }
        }

        /// <summary>
        /// Finds the first entity matching the predicate as no tracking.
        /// </summary>
        public virtual async Task<T> FindAsyncNoTracking(Expression<Func<T, bool>> predicate)
        {
            try
            {
                IQueryable<T> query = DbSet.AsNoTracking();

                if (predicate != null)
                    query = query.Where(predicate);

                query = ApplyOrganizationFilter(query); // Apply Organization Filter

                return await query.FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                HandleException(nameof(FindAsyncNoTracking), "An error occurred while finding an entity.",
                    $"Error occurred while finding an entity of type {typeof(T).Name}.", ex);
                throw;
            }
        }

        /// <summary>
        /// Counts entities matching the predicate.
        /// </summary>
        public virtual async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
        {
            try
            {
                return await DbSet.CountAsync(predicate);
            }
            catch (Exception ex)
            {
                HandleException(nameof(CountAsync), "An error occurred while counting entities.", $"Error occurred while counting entities of type {typeof(T).Name}.", ex);
                throw; // Rethrow the exception after logging
            }
        }

        /// <summary>
        /// Checks if an entity exists based on a key-value pair.
        /// </summary>
        public async Task<bool> IsExistsAsync<TValue>(string key, TValue value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(key))
                    throw new ArgumentException("Key cannot be null or empty.", nameof(key));

                var parameter = Expression.Parameter(typeof(T), "x");
                var property = Expression.Property(parameter, key);
                var constant = Expression.Constant(value);
                var equality = Expression.Equal(property, constant);
                var lambda = Expression.Lambda<Func<T, bool>>(equality, parameter);

                return await DbSet.AnyAsync(lambda);
            }
            catch (Exception ex)
            {
                HandleException(nameof(IsExistsAsync), "An error occurred while checking existence.", $"Error occurred while checking existence for entity type {typeof(T).Name}, key '[SensitiveData]', value '[SensitiveData]'.", ex);
                throw; // Rethrow the exception after logging
            }
        }

        /// <summary>
        /// Executes a stored procedure and maps the results to the entity class.
        /// </summary>
        public async Task<List<T>> ExecuteStoredProcedureAsync(string storedProcedureName, params SqlParameter[] parameters)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(storedProcedureName))
                    throw new ArgumentException("Stored procedure name cannot be null or empty.", nameof(storedProcedureName));

                // Handle null parameters safely
                var safeParameters = parameters?.Select(param =>
                {
                    if (param.Value == null)
                    {
                        param.Value = DBNull.Value; // Convert null to DBNull.Value
                    }
                    return param;
                }).ToArray() ?? Array.Empty<SqlParameter>();

                // Build the explicit EXEC command with parameter mapping
                var commandText = $"EXEC {storedProcedureName} ";

                // Add parameter mappings (exactly as you suggested)
                if (safeParameters.Length > 0)
                {
                    var paramMappings = safeParameters.Select(p => $"{p.ParameterName}={p.ParameterName}").ToArray();
                    commandText += string.Join(", ", paramMappings);
                }

                return await DbSet.FromSqlRaw(commandText, safeParameters).AsNoTracking().ToListAsync();
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 50000) // Custom error from stored procedure
                {
                    _logger.Error(sqlEx, nameof(ExecuteStoredProcedureAsync), $"Custom error from stored procedure: {storedProcedureName}");
                    throw new DataAccessException(sqlEx.Message, sqlEx, _logger);
                }
                HandleException(nameof(ExecuteStoredProcedureAsync), "An SQL error occurred while executing the stored procedure.",
                    $"SQL error occurred while executing stored procedure '[SensitiveData]'.", sqlEx);
                throw; // Rethrow the exception after logging
            }
            catch (Exception ex)
            {
                HandleException(nameof(ExecuteStoredProcedureAsync), "An error occurred while executing the stored procedure.",
                    $"Error occurred while executing stored procedure '[SensitiveData]'.", ex);
                throw; // Rethrow the exception after logging
            }
        }

        public async Task<PaginatedDataModel<T>> ExecuteStoredProcedureWithPaginationAsync(
        string storedProcedureName,
        int pageNumber = 1,
        int pageSize = 10,
        params SqlParameter[] parameters)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(storedProcedureName))
                        throw new ArgumentException("Stored procedure name cannot be null or empty.", nameof(storedProcedureName));
                    ValidatePaginationParameters(pageNumber, pageSize);

                    // Handle null parameters safely
                    var safeParameters = parameters?.Select(param =>
                    {
                        if (param.Value == null)
                        {
                            param.Value = DBNull.Value;
                        }
                        return param;
                    }).ToArray() ?? Array.Empty<SqlParameter>();

                    // Add pagination parameters (NO totalCountParam)
                    var pageNumberParam = new SqlParameter("@PageNumber", pageNumber);
                    var pageSizeParam = new SqlParameter("@PageSize", pageSize);

                    // Combine all parameters
                    var allParameters = safeParameters
                        .Concat(new[] { pageNumberParam, pageSizeParam })
                        .ToArray();

                    // Build the EXEC command
                    var commandText = $"EXEC {storedProcedureName} ";
                    if (allParameters.Length > 0)
                    {
                        var paramMappings = allParameters.Select(p => $"{p.ParameterName}={p.ParameterName}").ToArray();
                        commandText += string.Join(", ", paramMappings);
                    }

                    // Execute stored procedure
                    var data = await DbSet.FromSqlRaw(commandText, allParameters).AsNoTracking().ToListAsync();

                    // Get total count from the first record's TotalRecords property
                    int totalCount = 0;
                    if (data.Any())
                    {
                        // Assuming your entity T has a TotalRecords property
                        var firstItem = data.First();
                        var totalRecordsProperty = typeof(T).GetProperty("TotalCount");
                        if (totalRecordsProperty != null)
                        {
                            totalCount = Convert.ToInt32(totalRecordsProperty.GetValue(firstItem));
                        }
                    }

                    return new PaginatedDataModel<T>(data, totalCount, pageNumber, pageSize);
                }
                catch (SqlException sqlEx)
                {
                    if (sqlEx.Number == 50000)
                    {
                        _logger.Error(sqlEx, nameof(ExecuteStoredProcedureWithPaginationAsync),
                            $"Custom error from stored procedure: {storedProcedureName}");
                        throw new DataAccessException(sqlEx.Message, sqlEx, _logger);
                    }
                    HandleException(nameof(ExecuteStoredProcedureWithPaginationAsync),
                        "An SQL error occurred while executing the paginated stored procedure.",
                        $"SQL error occurred while executing paginated stored procedure '[SensitiveData]'.", sqlEx);
                    throw;
                }
                catch (Exception ex)
                {
                    HandleException(nameof(ExecuteStoredProcedureWithPaginationAsync),
                        "An error occurred while executing the paginated stored procedure.",
                        $"Error occurred while executing paginated stored procedure '[SensitiveData]'.", ex);
                    throw;
                }
            }

        /// <summary>
        /// Executes a custom SQL function and returns a single scalar value.
        /// </summary>
        public async Task<TResult> ExecuteScalarSqlFunctionAsync<TResult>(string sqlFunctionQuery, params object[] parameters)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sqlFunctionQuery))
                    throw new ArgumentException("SQL function query cannot be null or empty.", nameof(sqlFunctionQuery));

                // Use ADO.NET to execute the scalar query
                return await ExecuteScalar<TResult>(sqlFunctionQuery, parameters);
            }
            catch (Exception ex)
            {
                HandleException(nameof(ExecuteScalarSqlFunctionAsync), "An error occurred while executing the scalar SQL function.", $"Error occurred while executing scalar SQL function '[SensitiveData]'.", ex);
                throw; // Rethrow the exception after logging
            }
        }

        /// <summary>
        /// Executes a raw SQL query and returns a single scalar value.
        /// </summary>
        public async Task<TResult> ExecuteScalarRawSqlAsync<TResult>(string sqlQuery, params object[] parameters)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sqlQuery))
                    throw new ArgumentException("SQL query cannot be null or empty.", nameof(sqlQuery));

                // Use ADO.NET to execute the scalar query
                return await ExecuteScalar<TResult>(sqlQuery, parameters);
            }
            catch (Exception ex)
            {
                HandleException(nameof(ExecuteScalarRawSqlAsync), "An error occurred while executing the scalar raw SQL query.", $"Error occurred while executing scalar raw SQL query '[SensitiveData]'.", ex);
                throw; // Rethrow the exception after logging
            }
        }

        public async Task<int> ExecuteSqlRawAsync(string sqlCommand, params object[] parameters)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sqlCommand))
                    throw new ArgumentException("SQL command cannot be null or empty.", nameof(sqlCommand));

                return await _dbContext.Database.ExecuteSqlRawAsync(sqlCommand, parameters);
            }
            catch (Exception ex)
            {
                _logger.Error("Error executing SQL command", ex);
                throw;
            }
        }

        /// <summary>
        /// Internal method to execute a scalar query using ADO.NET.
        /// </summary>
        private async Task<TResult> ExecuteScalar<TResult>(string sql, params object[] parameters)
        {
            using (var command = _dbContext.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = sql;
                command.CommandType = System.Data.CommandType.Text;

                // Add parameters to the command
                if (parameters != null && parameters.Length > 0)
                {
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        var parameter = command.CreateParameter();
                        parameter.ParameterName = $"@p{i}";
                        parameter.Value = parameters[i] ?? DBNull.Value;
                        command.Parameters.Add(parameter);
                    }
                }

                // Open the connection if it's closed
                if (command.Connection.State == System.Data.ConnectionState.Closed)
                {
                    command.Connection.Open();
                }

                // Execute the scalar query
                var result = await command.ExecuteScalarAsync();

                // Convert the result to the desired type
                return result == DBNull.Value ? default(TResult) : (TResult)Convert.ChangeType(result, typeof(TResult));
            }
        }

        /// <summary>
        /// Logs and rethrows exceptions with detailed information.
        /// </summary>
        private void HandleException(string methodName, string userMessage, string logMessage, Exception ex)
        {
            // Log detailed message for analysis
            _logger.Error(ex, $"[{methodName}] {logMessage}");

            // Throw exception with a general message for users
            throw new DataAccessException(userMessage, ex, _logger);
        }

        /// <summary>
        /// Validates pagination parameters.
        /// </summary>
        private void ValidatePaginationParameters(int pageNumber, int pageSize)
        {
            if (pageNumber <= 0)
                throw new ArgumentException("Page number must be greater than zero.", nameof(pageNumber));

            if (pageSize <= 0)
                throw new ArgumentException("Page size must be greater than zero.", nameof(pageSize));
        }
    }
}