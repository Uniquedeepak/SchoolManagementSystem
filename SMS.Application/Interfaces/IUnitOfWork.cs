using SMS.Domain.Entities;

namespace SMS.Application.Interfaces
{
    public interface IUnitOfWork
    {
        // ================= CORE =================
        IRepository<Student> Students { get; }
        IRepository<ClassRoom> ClassRooms { get; }
        IRepository<ClassMaster> ClassMasters { get; }
        IRepository<AcademicSession> AcademicSessions { get; }

        // ================= FEE =================
        IRepository<FeeType> FeeTypes { get; }
        IRepository<FeeStructure> FeeStructures { get; }
        IRepository<FeeDemand> FeeDemands { get; }
        IRepository<FeeDemandDetail> FeeDemandDetails { get; }

        IFeeCollectionRepository FeeCollections { get; }
        IRepository<FeeCollectionDetail> FeeCollectionDetails { get; }

        IRepository<FeeAdjustment> FeeAdjustments { get; }

        // ================= CONCESSION =================
        IRepository<ConcessionType> ConcessionTypes { get; }
        IRepository<StudentConcession> StudentConcessions { get; }

        // ================= LATE FEE =================
        IRepository<LateFeeRule> LateFeeRules { get; }

        // ================= TRANSPORT =================
        IRepository<TransportRoute> TransportRoutes { get; }
        IRepository<StudentTransport> StudentTransports { get; }

        // ================= SETTINGS =================
        IRepository<AppSetting> AppSettings { get; }

        // ================= COMMON =================
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();

        IRepository<T> Repository<T>() where T : class;
    }
}