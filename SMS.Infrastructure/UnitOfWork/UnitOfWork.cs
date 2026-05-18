using Microsoft.EntityFrameworkCore.Storage;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;
using SMS.Infrastructure.Repositories;
using System.Collections.Concurrent;

namespace SMS.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly SchoolDbContext _context;
        private IDbContextTransaction? _transaction;

        // ================= REPOSITORY CACHE =================
        private readonly ConcurrentDictionary<Type, object> _repositories = new();

        public UnitOfWork(SchoolDbContext context)
        {
            _context = context;
        }

        // ================= CORE =================
        public IRepository<Student> Students => Repository<Student>();

        public IRepository<ClassRoom> ClassRooms => Repository<ClassRoom>();

        public IRepository<ClassMaster> ClassMasters => Repository<ClassMaster>();

        public IRepository<AcademicSession> AcademicSessions => Repository<AcademicSession>();

        // ================= FEE =================
        public IRepository<FeeType> FeeTypes => Repository<FeeType>();
        public IRepository<FeeStructure> FeeStructures => Repository<FeeStructure>();
        public IRepository<FeeDemand> FeeDemands => Repository<FeeDemand>();
        public IRepository<FeeDemandDetail> FeeDemandDetails => Repository<FeeDemandDetail>();

        public IFeeCollectionRepository FeeCollections =>
            GetCustomRepository<FeeCollection, IFeeCollectionRepository>(
                () => new FeeCollectionRepository(_context)
            );

        public IRepository<FeeCollectionDetail> FeeCollectionDetails => Repository<FeeCollectionDetail>();
        public IRepository<FeeAdjustment> FeeAdjustments => Repository<FeeAdjustment>();

        // ================= CONCESSION =================
        public IRepository<ConcessionType> ConcessionTypes => Repository<ConcessionType>();
        public IRepository<StudentConcession> StudentConcessions => Repository<StudentConcession>();

        // ================= LATE FEE =================
        public IRepository<LateFeeRule> LateFeeRules => Repository<LateFeeRule>();

        // ================= TRANSPORT =================
        public IRepository<TransportRoute> TransportRoutes => Repository<TransportRoute>();
        public IRepository<StudentTransport> StudentTransports => Repository<StudentTransport>();

        // ================= SETTINGS =================
        public IRepository<AppSetting> AppSettings => Repository<AppSetting>();

        // ================= GENERIC REPOSITORY =================
        public IRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);

            if (_repositories.TryGetValue(type, out var repo))
                return (IRepository<T>)repo;

            var newRepo = new Repository<T>(_context);
            _repositories[type] = newRepo;

            return newRepo;
        }

        // ================= CUSTOM REPOSITORY =================
        private TRepo GetCustomRepository<TEntity, TRepo>(Func<TRepo> factory)
            where TEntity : class
            where TRepo : class
        {
            var type = typeof(TEntity);

            if (_repositories.TryGetValue(type, out var repo))
                return (TRepo)repo;

            var newRepo = factory();
            _repositories[type] = newRepo!;

            return newRepo;
        }

        // ================= SAVE =================
        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        // ================= TRANSACTION =================
        public async Task BeginTransactionAsync()
        {
            if (_transaction != null)
                return;

            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            try
            {
                await _context.SaveChangesAsync();

                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
            catch
            {
                await RollbackAsync();
                throw;
            }
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        // ================= DISPOSE =================
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}