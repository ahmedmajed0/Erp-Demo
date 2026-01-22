using DAL.ApplicationContext;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Repositories;
using Domains.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Serilog;

namespace DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();
        private bool _disposed;
        private IDbContextTransaction _transaction;
        private readonly IRequestContextService _requestContext;
        private readonly ILogger _logger;
        private int _transactionsCount = 0;

        public UnitOfWork(ApplicationDbContext context, IRequestContextService requestContext, ILogger logger)
        {
            _context = context;
            _requestContext = requestContext;
            _logger = logger;
        }

        public IRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);
            if (!_repositories.TryGetValue(type, out var repo))
            {
                repo = new Repository<T>(_context, _requestContext, _logger);
                _repositories[type] = repo;
            }
            return (IRepository<T>)repo;
        }

        public ITableRepository<TD> TableRepository<TD>() where TD : BaseEntity
        {
            var type = typeof(TD);
            if (!_repositories.TryGetValue(type, out var repo))
            {
                repo = new TableRepository<TD>(_context, _requestContext, _logger);
                _repositories[type] = repo;
            }
            return (ITableRepository<TD>)repo;
        }
        public DbContext GetContext() => _context; // Add this method

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            //_transaction = await _context.Database.BeginTransactionAsync();
            //return _transaction;
            if (_transactionsCount == 0)
            {
                _transaction = await _context.Database.BeginTransactionAsync();
            }

            ++_transactionsCount;
            return _transaction;
        }

        public async Task<int> CommitAsync()
        {
            if (_transactionsCount == 0)
            {
                throw new InvalidOperationException("CommitAsync called without an active transaction");
            }

            _transactionsCount--;

            // Only commit when we've unwound all nested transactions
            if (_transactionsCount == 0)
            {
                var result = await _context.SaveChangesAsync();
                await _transaction.CommitAsync();
                _transaction?.Dispose();
                _transaction = null;
                return result;
            }

            return 0;
        }

        public void Rollback()
        {
            _transaction?.Rollback();
            _transaction?.Dispose();
            _transaction = null!;

            // CRITICAL FIX: Reset counter on rollback
            _transactionsCount = 0;
        }

        public async Task DisposeAsync()
        {
            if (!_disposed)
            {
                _transaction?.Dispose();
                await _context.DisposeAsync();
                _repositories.Clear();
                _transactionsCount = 0;
                _disposed = true;
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                // Ensure transaction is cleaned up
                if (_transaction != null)
                {
                    _logger.Warning("Transaction was not properly committed or rolled back before disposal");
                    _transaction.Rollback();
                    _transaction = null;
                }

                _transaction?.Dispose();
                _context.Dispose();
                _repositories.Clear();
                _transactionsCount = 0;
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }

}
