using DAL.ApplicationContext;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using DAL.Exceptions;
using DAL.ResultModels;
using Domains.Contracts;
using Domains.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Shared.GeneralModels.PaginationModels;
using System.Linq.Expressions;

namespace DAL.Repositories
{
    public class TableRepository<T> : Repository<T>, ITableRepository<T> where T : BaseEntity
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IRequestContextService _requestContext;
        private readonly ILogger _logger;

        protected DbSet<T> DbSet => _dbContext.Set<T>();

        public TableRepository(ApplicationDbContext dbContext, IRequestContextService requestContext, ILogger logger) : base(dbContext, requestContext, logger)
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
        /// Retrieves all active entities (IsDeleted == false).
        /// </summary>
        public override async Task<IEnumerable<T>> GetAllAsync()
        {
            try
            {
                //return await DbSet.AsNoTracking().Where(e => e.IsDeleted == false).ToListAsync();

                var query = DbSet.AsNoTracking().Where(e => e.IsDeleted == false);
                query = ApplyOrganizationFilter(query); //  Apply Organization filter
                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                HandleException(nameof(GetAllAsync), $"Error occurred while retrieving all active entities of type {typeof(T).Name}.", ex);
                throw;
            }
        }

        /// <summary>
        /// Retrieves entities based on a predicate, filtering only active records.
        /// </summary>
        public override async Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>> predicate = null)
        {
            try
            {
                IQueryable<T> query = DbSet.AsNoTracking();

                query = ApplyOrganizationFilter(query);

                query = query.Where(e => e.IsDeleted == false);

                if (predicate != null)
                    query = query.Where(predicate);

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                HandleException(nameof(GetAsync), $"Error occurred while filtering active entities of type {typeof(T).Name}.", ex);
                throw;
            }
        }

        /// <summary>
        /// Retrieves paginated data.
        /// </summary>
        public override async Task<PaginatedDataModel<T>> GetPageAsync(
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
        /// Finds an entity by its ID.
        /// </summary>
        public async Task<T> FindByIdAsync(Guid id)
        {
            try
            {
                var data = await DbSet.FindAsync(id);
                if (data == null)
                    throw new NotFoundException($"Entity of type {typeof(T).Name} with ID {id} not found.", _logger);

                return data;
            }
            catch (NotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                HandleException(nameof(FindByIdAsync), $"Error occurred while finding an entity of type {typeof(T).Name} with ID {id}.", ex);
                throw;
            }
        }

        /// <summary>
        /// Saves or updates an entity based on its key and outputs the ID of the saved entity.
        /// </summary>
        public async Task<SaveResult> SaveAsync(T model)
        {
            try
            {
                if (model.Id == Guid.Empty)
                    return await CreateAsync(model);
                else
                    return await UpdateAsync(model);
            }
            catch (Exception ex)
            {
                HandleException(nameof(SaveAsync), $"Error occurred while saving or updating an entity of type {typeof(T).Name}.", ex);
                throw;
            }
        }

        /// <summary>
        /// Creates a new entity.
        /// </summary>
        public async Task<SaveResult> CreateAsync(T model)
        {
            try
            {
                var id = Guid.NewGuid();

                // if this entity has this scope add it 
                if (model is IOrganizationScoped scoped)
                {
                    scoped.OrganizationId = _requestContext.OrganizationId;
                }

                model.Id = id;
                model.CreatedDateUtc = DateTime.UtcNow;
                model.CreatedBy = _requestContext.UserId;
                model.IsDeleted = false;

                await DbSet.AddAsync(model);
                var result = await _dbContext.SaveChangesAsync() > 0;
                if (!result)
                    throw new DataAccessException($"Failed to create entity of type {typeof(T).Name}.", _logger);
                return new SaveResult() { Success = true, Id = id };
            }
            catch (DbUpdateException dbEx)
            {
                HandleException(nameof(CreateAsync), $"Conflict error while creating an entity of type {typeof(T).Name}.", dbEx);
                throw;
            }
            catch (Exception ex)
            {
                HandleException(nameof(CreateAsync), $"Error occurred while creating an entity of type {typeof(T).Name}.", ex);
                throw;
            }
        }

        /// <summary>
        /// Updates an existing entity.
        /// </summary>
        public async Task<SaveResult> UpdateAsync(T model)
        {
            try
            {
                var existingEntity = await DbSet.AsNoTracking().FirstOrDefaultAsync(e => e.Id == model.Id);

                if (existingEntity == null)
                    throw new DataAccessException($"Entity with key {model.Id} not found.", _logger);

                // Copy OrgId if entity is scoped
                if (existingEntity is IOrganizationScoped existingScoped &&  model is IOrganizationScoped modelScoped)
                {
                    modelScoped.OrganizationId = existingScoped.OrganizationId;
                }

                model.UpdatedDateUtc = DateTime.UtcNow;
                model.UpdatedBy = _requestContext.UserId;
                model.CreatedBy = existingEntity.CreatedBy;
                model.IsDeleted = existingEntity.IsDeleted;
                model.CreatedDateUtc = existingEntity.CreatedDateUtc;

                DbSet.Entry(model).State = EntityState.Modified;
                var result = await _dbContext.SaveChangesAsync() > 0;
                if (!result)
                    throw new DataAccessException($"Failed to update entity with key {model.Id}.", _logger);
                return new SaveResult() { Success = true, Id = model.Id };
            }
            catch (DbUpdateConcurrencyException concurrencyEx)
            {
                HandleException(nameof(UpdateAsync), $"Concurrency error while updating an entity of type {typeof(T).Name}, ID {model.Id}.", concurrencyEx);
                throw;
            }
            catch (Exception ex)
            {
                HandleException(nameof(UpdateAsync), $"Error occurred while updating an entity of type {typeof(T).Name}, ID {model.Id}.", ex);
                throw;
            }
        }

        /// <summary>
        /// Updates the CurrentState of an entity.
        /// </summary>
        public async Task<bool> DeleteAsync(Guid entityId, bool newValue = true)
        {
            try
            {
                var entity = await DbSet.FindAsync(entityId);

                if (entity == null)
                    throw new NotFoundException($"Entity of type {typeof(T).Name} with ID {entityId} not found.", _logger);

                entity.IsDeleted = newValue;
                entity.UpdatedDateUtc = DateTime.UtcNow;
                entity.UpdatedBy = _requestContext.UserId;

                DbSet.Update(entity);
                return await _dbContext.SaveChangesAsync() > 0;
            }
            catch (DbUpdateException dbEx)
            {
                HandleException(nameof(DeleteAsync), $"Database update error while updating CurrentState for entity type {typeof(T).Name}, ID {entityId}.", dbEx);
                throw;
            }
            catch (Exception ex)
            {
                HandleException(nameof(DeleteAsync), $"Error occurred while updating CurrentState for entity type {typeof(T).Name}, ID {entityId}.", ex);
                throw;
            }
        }

        /// <summary>
        /// Permanently deletes an entity by its ID.
        /// </summary>
        public async Task<bool> HardDeleteAsync(Guid id)
        {
            try
            {
                var entityToDelete = await DbSet.SingleOrDefaultAsync(e => e.Id == id);

                if (entityToDelete == null)
                    throw new DataAccessException($"Entity with key {id} not found.", _logger);

                DbSet.Remove(entityToDelete);

                return await _dbContext.SaveChangesAsync() > 0;
            }
            catch (DbUpdateConcurrencyException concurrencyEx)
            {
                HandleException(nameof(HardDeleteAsync), $"Concurrency error while hard deleting an entity of type {typeof(T).Name}, ID {id}.", concurrencyEx);
                throw;
            }
            catch (Exception ex)
            {
                HandleException(nameof(HardDeleteAsync), $"Error occurred while hard deleting an entity of type {typeof(T).Name}, ID {id}.", ex);
                throw;
            }
        }

        /// <summary>
        /// Saves all pending changes to the database.
        /// </summary>
        public async Task<bool> SaveChangeAsync()
        {
            try
            {
                return await _dbContext.SaveChangesAsync() > 0;
            }
            catch (DbUpdateConcurrencyException concurrencyEx)
            {
                HandleException(nameof(SaveChangeAsync), $"Concurrency error while saving changes for entity type {typeof(T).Name}.", concurrencyEx);
                throw;
            }
            catch (Exception ex)
            {
                HandleException(nameof(SaveChangeAsync), $"Error occurred while saving changes for entity type {typeof(T).Name}.", ex);
                throw;
            }
        }

        /// <summary>
        /// Logs and rethrows exceptions with detailed information.
        /// </summary>
        public async Task<bool> AddRangeAsync(IEnumerable<T> entities)
        {
            try
            {

                var utcNow = DateTime.UtcNow;

                foreach (var entity in entities)
                {
                    entity.Id = Guid.NewGuid();
                    entity.CreatedDateUtc = utcNow;
                    entity.CreatedBy = _requestContext.UserId;
                    entity.IsDeleted = false;

                    // Copy OrgId if entity is scoped
                    if (entity is IOrganizationScoped scoped)
                    {
                        scoped.OrganizationId = _requestContext.OrganizationId;
                    }
                }

                DbSet.AddRange(entities);
                var changes = await _dbContext.SaveChangesAsync() > 0;

                return changes;
            }
            catch (Exception ex)
            {
                HandleException(nameof(AddRangeAsync), $"Error occurred while adding multiple entities of type {typeof(T).Name}.", ex);
                throw;
            }
        }


        public async Task<bool> BulkSoftDeleteAsync(IEnumerable<Guid> ids)
        {
            try
            {
                var entities = await DbSet
                    .Where(e => ids.Contains(e.Id) && !e.IsDeleted)
                    .ToListAsync();

                if (!entities.Any()) return true;

                var utcNow = DateTime.UtcNow;
                foreach (var entity in entities)
                {
                    entity.IsDeleted = true;
                    entity.UpdatedDateUtc = utcNow;
                    entity.UpdatedBy = _requestContext.UserId;
                }

                DbSet.UpdateRange(entities);
                return await _dbContext.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                HandleException(nameof(BulkSoftDeleteAsync),
                    $"Error occurred while bulk soft deleting entities of type {typeof(T).Name}.", ex);
                throw;
            }
        }
        private void HandleException(string methodName, string message, Exception ex)
        {
            // Log detailed message for analysis
            _logger.Error(ex, $"[{methodName}] {message}");

            // Throw exception with a general message for users
            throw new DataAccessException(message, ex, _logger);
        }
    }
}
