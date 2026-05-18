using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SMS.Domain.Entities;
using SMS.Domain.Entities.Identity;
using SMS.Domain.Enums;

namespace SMS.Infrastructure.Data
{
    public class SchoolDbContext : IdentityDbContext<ApplicationUser>
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
            : base(options)
        {
        }

        // =====================================================
        // STUDENTS
        // =====================================================

        public DbSet<Student> Students => Set<Student>();
        public DbSet<StudentCategory> StudentCategories => Set<StudentCategory>();

        // =====================================================
        // CLASS MANAGEMENT
        // =====================================================

        public DbSet<ClassMaster> ClassMasters => Set<ClassMaster>();
        public DbSet<ClassRoom> ClassRooms => Set<ClassRoom>();
        public DbSet<Section> Sections => Set<Section>();
        public DbSet<ClassStream> Streams => Set<ClassStream>();
        public DbSet<AcademicSession> AcademicSessions => Set<AcademicSession>();

        // =====================================================
        // SETTINGS
        // =====================================================

        public DbSet<AppSetting> AppSettings => Set<AppSetting>();

        // =====================================================
        // FEES
        // =====================================================

        public DbSet<FeeType> FeeTypes => Set<FeeType>();
        public DbSet<FeeStructure> FeeStructures => Set<FeeStructure>();
       
        public DbSet<FeeRule> FeeRules => Set<FeeRule>();
        public DbSet<FeeRuleMonth> FeeRuleMonths => Set<FeeRuleMonth>();

        public DbSet<FeeDemand> FeeDemands => Set<FeeDemand>();
        public DbSet<FeeDemandDetail> FeeDemandDetails => Set<FeeDemandDetail>();

        public DbSet<FeeCollection> FeeCollections => Set<FeeCollection>();
        public DbSet<FeeCollectionDetail> FeeCollectionDetails => Set<FeeCollectionDetail>();

        public DbSet<FeeAdjustment> FeeAdjustments => Set<FeeAdjustment>();

        public DbSet<ConcessionType> ConcessionTypes => Set<ConcessionType>();
        public DbSet<StudentConcession> StudentConcessions => Set<StudentConcession>();

        public DbSet<FeeFrequency> FeeFrequencies => Set<FeeFrequency>();

        // =====================================================
        // TRANSPORT
        // =====================================================

        public DbSet<TransportRoute> TransportRoutes => Set<TransportRoute>();
        public DbSet<StudentTransport> StudentTransports => Set<StudentTransport>();

        public DbSet<LateFeeRule> LateFeeRules => Set<LateFeeRule>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =====================================================
            // STUDENT
            // =====================================================

            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasIndex(x => x.AdmissionNo).IsUnique();

                entity.HasIndex(x => x.AadhaarNo).IsUnique();

                entity.HasIndex(x => x.APAARId).IsUnique();

                entity.Property(x => x.Gender).HasConversion<int>();

                entity.Property(x => x.Status).HasConversion<int>();

                entity.Property(x => x.BloodGroup).HasConversion<int?>();

                entity.HasOne(x => x.ClassRoom)
                    .WithMany(x => x.Students)
                    .HasForeignKey(x => x.ClassRoomId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.StudentCategory)
                    .WithMany(x => x.Students)
                    .HasForeignKey(x => x.StudentCategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // =====================================================
            // CLASS MASTER
            // =====================================================

            modelBuilder.Entity<ClassMaster>(entity =>
            {
                entity.HasIndex(x => x.Name).IsUnique();

                entity.Property(x => x.Name)
                    .HasMaxLength(50)
                    .IsRequired();
            });

            // =====================================================
            // SECTION
            // =====================================================

            modelBuilder.Entity<Section>(entity =>
            {
                entity.HasIndex(x => x.Name).IsUnique();

                entity.Property(x => x.Name)
                    .HasMaxLength(20)
                    .IsRequired();
            });

            // =====================================================
            // STREAM
            // =====================================================

            modelBuilder.Entity<ClassStream>(entity =>
            {
                entity.HasIndex(x => x.Name).IsUnique();

                entity.Property(x => x.Name)
                    .HasMaxLength(50)
                    .IsRequired();
            });

            // =====================================================
            // CLASS ROOM
            // =====================================================

            modelBuilder.Entity<ClassRoom>(entity =>
            {
                entity.HasIndex(x => new
                {
                    x.ClassMasterId,
                    x.SectionId,
                    x.StreamId,
                    x.AcademicSessionId
                }).IsUnique();

                entity.HasOne(x => x.ClassMaster)
                    .WithMany(x => x.ClassRooms)
                    .HasForeignKey(x => x.ClassMasterId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Section)
                    .WithMany(x => x.ClassRooms)
                    .HasForeignKey(x => x.SectionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Stream)
                    .WithMany(x => x.ClassRooms)
                    .HasForeignKey(x => x.StreamId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.AcademicSession)
                    .WithMany(x => x.ClassRooms)
                    .HasForeignKey(x => x.AcademicSessionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // =====================================================
            // STUDENT CATEGORY
            // =====================================================

            modelBuilder.Entity<StudentCategory>(entity =>
            {
                entity.HasIndex(x => x.Name).IsUnique();

                entity.Property(x => x.Name)
                    .HasMaxLength(50)
                    .IsRequired();
            });

            // =====================================================
            // ACADEMIC SESSION
            // =====================================================

            modelBuilder.Entity<AcademicSession>(entity =>
            {
                entity.HasIndex(x => x.Name).IsUnique();
            });

            // =====================================================
            // APP SETTINGS
            // =====================================================

            modelBuilder.Entity<AppSetting>(entity =>
            {
                entity.HasIndex(x => x.Key).IsUnique();

                entity.HasIndex(x => new
                {
                    x.Key,
                    x.AcademicSessionId
                }).IsUnique();
            });

            // =====================================================
            // FEE STRUCTURE
            // =====================================================

            modelBuilder.Entity<FeeStructure>(entity =>
            {
                entity.HasOne(x => x.ClassRoom)
                    .WithMany(x => x.FeeStructures)
                    .HasForeignKey(x => x.ClassRoomId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.FeeType)
                    .WithMany()
                    .HasForeignKey(x => x.FeeTypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.FeeFrequency)
                    .WithMany()
                    .HasForeignKey(x => x.FeeFrequencyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(x => x.Rules)
                    .WithOne(x => x.FeeStructure)
                    .HasForeignKey(x => x.FeeStructureId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(x => x.Amount)
                    .HasColumnType("decimal(18,2)");
            });
            // =====================================================
            // FEE RULE
            // =====================================================

            modelBuilder.Entity<FeeRule>(entity =>
            {
                entity.Property(x => x.RuleType).HasConversion<int>();
            });

            // =====================================================
            // FEE RULE MONTH
            // =====================================================

            modelBuilder.Entity<FeeRuleMonth>(entity =>
            {
                entity.Property(x => x.Month).HasConversion<int>();
            });

            // =====================================================
            // FEE DEMAND
            // =====================================================

            modelBuilder.Entity<FeeDemand>(entity =>
            {
                entity.HasIndex(x => new
                {
                    x.StudentId,
                    x.Month
                }).IsUnique();
            });

            // =====================================================
            // FEE COLLECTION
            // =====================================================

            modelBuilder.Entity<FeeCollection>(entity =>
            {
                entity.HasIndex(x => x.ReceiptNo).IsUnique();
            });

            // =====================================================
            // TRANSPORT
            // =====================================================

            modelBuilder.Entity<StudentTransport>(entity =>
            {
                entity.HasOne(x => x.Student)
                    .WithOne(x => x.StudentTransport)
                    .HasForeignKey<StudentTransport>(x => x.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}