using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SMS.Domain.Entities;
using SMS.Domain.Entities.Identity;
using SMS.Domain.Enums;
using SMS.Infrastructure.Data;
using SMS.Shared.Constants;

namespace SMS.Infrastructure.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<SchoolDbContext>();

            var roleManager =
                scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.MigrateAsync();

            // =====================================================
            // IDENTITY
            // =====================================================

            await SeedRoles(roleManager);

            await SeedAdmin(userManager);

            // =====================================================
            // MASTER DATA
            // =====================================================

            await SeedAcademicSessions(context);

            await SeedSections(context);

            await SeedStreams(context);

            await SeedStudentCategories(context);

            await SeedFeeFrequencies(context);

            await SeedClassMasters(context);

            await SeedClassRooms(context);

            // =====================================================
            // CORE DATA
            // =====================================================

            await SeedStudents(context);

            await SeedFeeTypes(context);

            await SeedFeeStructures(context);

            await SeedConcessions(context);

            await SeedSettings(context);
        }

        // =====================================================
        // ROLES
        // =====================================================

        private static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            var roles = new[]
            {
                Roles.Admin,
                Roles.Principal,
                Roles.Accountant,
                Roles.Clerk
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        // =====================================================
        // ADMIN USER
        // =====================================================

        private static async Task SeedAdmin(
            UserManager<ApplicationUser> userManager)
        {
            const string email = "admin@school.com";

            var user = await userManager.FindByEmailAsync(email);

            if (user != null)
                return;

            user = new ApplicationUser
            {
                UserName = "admin",
                Email = email,
                FullName = "System Admin",
                EmailConfirmed = true,
                IsActive = true
            };

            await userManager.CreateAsync(user, "Admin@123");

            await userManager.AddToRoleAsync(user, Roles.Admin);
        }

        // =====================================================
        // ACADEMIC SESSION
        // =====================================================

        private static async Task SeedAcademicSessions(
            SchoolDbContext context)
        {
            if (await context.AcademicSessions.AnyAsync())
                return;

            await context.AcademicSessions.AddAsync(new AcademicSession
            {
                Id = Guid.NewGuid(),
                Name = "2025-2026",
                StartDate = new DateTime(2025, 4, 1),
                EndDate = new DateTime(2026, 3, 31),
                IsActive = true
            });

            await context.SaveChangesAsync();
        }

        // =====================================================
        // SECTION
        // =====================================================

        private static async Task SeedSections(SchoolDbContext context)
        {
            if (await context.Sections.AnyAsync())
                return;

            await context.Sections.AddRangeAsync(new List<Section>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "A",
                    DisplayOrder = 1
                },

                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "B",
                    DisplayOrder = 2
                },

                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "C",
                    DisplayOrder = 3
                },

                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "D",
                    DisplayOrder = 4
                }
            });

            await context.SaveChangesAsync();
        }

        // =====================================================
        // STREAMS
        // =====================================================

        private static async Task SeedStreams(SchoolDbContext context)
        {
            if (await context.Streams.AnyAsync())
                return;

            await context.Streams.AddRangeAsync(new List<ClassStream>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Science",
                    DisplayOrder = 1
                },

                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Commerce",
                    DisplayOrder = 2
                },

                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Arts",
                    DisplayOrder = 3
                }
            });

            await context.SaveChangesAsync();
        }

        // =====================================================
        // STUDENT CATEGORY
        // =====================================================

        private static async Task SeedStudentCategories(
            SchoolDbContext context)
        {
            if (await context.StudentCategories.AnyAsync())
                return;

            await context.StudentCategories.AddRangeAsync(
                new List<StudentCategory>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        Name = "General"
                    },

                    new()
                    {
                        Id = Guid.NewGuid(),
                        Name = "OBC"
                    },

                    new()
                    {
                        Id = Guid.NewGuid(),
                        Name = "SC"
                    },

                    new()
                    {
                        Id = Guid.NewGuid(),
                        Name = "ST"
                    },

                    new()
                    {
                        Id = Guid.NewGuid(),
                        Name = "EWS"
                    }
                });

            await context.SaveChangesAsync();
        }

        // =====================================================
        // FEE FREQUENCY
        // =====================================================

        private static async Task SeedFeeFrequencies(
            SchoolDbContext context)
        {
            if (await context.FeeFrequencies.AnyAsync())
                return;

            await context.FeeFrequencies.AddRangeAsync(
                new List<FeeFrequency>
                {
                    new()
                    {
                        Name = "Monthly",
                        MonthsInterval = 1,
                        DisplayOrder = 1
                    },

                    new()
                    {
                        Name = "Quarterly",
                        MonthsInterval = 3,
                        DisplayOrder = 2
                    },

                    new()
                    {
                        Name = "Annual",
                        MonthsInterval = 12,
                        DisplayOrder = 3
                    },

                    new()
                    {
                        Name = "Custom",
                        MonthsInterval = 0,
                        DisplayOrder = 4
                    }
                });

            await context.SaveChangesAsync();
        }

        // =====================================================
        // CLASS MASTER
        // =====================================================

        private static async Task SeedClassMasters(
            SchoolDbContext context)
        {
            if (await context.ClassMasters.AnyAsync())
                return;

            var classes = new List<ClassMaster>();

            for (int i = 1; i <= 12; i++)
            {
                classes.Add(new ClassMaster
                {
                    Id = Guid.NewGuid(),
                    Name = i.ToString(),
                    DisplayOrder = i
                });
            }

            await context.ClassMasters.AddRangeAsync(classes);

            await context.SaveChangesAsync();
        }

        // =====================================================
        // CLASS ROOM
        // =====================================================

        private static async Task SeedClassRooms(
            SchoolDbContext context)
        {
            if (await context.ClassRooms.AnyAsync())
                return;

            var session = await context.AcademicSessions
                .FirstAsync(x => x.IsActive);

            var sectionA = await context.Sections
                .FirstAsync(x => x.Name == "A");

            var science = await context.Streams
                .FirstAsync(x => x.Name == "Science");

            var class9 = await context.ClassMasters
                .FirstAsync(x => x.Name == "9");

            var class10 = await context.ClassMasters
                .FirstAsync(x => x.Name == "10");

            await context.ClassRooms.AddRangeAsync(new List<ClassRoom>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    ClassMasterId = class9.Id,
                    SectionId = sectionA.Id,
                    StreamId = science.Id,
                    AcademicSessionId = session.Id,
                    DisplayName = "Class 9 A - Science",
                    Capacity = 50,
                    IsActive = true
                },

                new()
                {
                    Id = Guid.NewGuid(),
                    ClassMasterId = class10.Id,
                    SectionId = sectionA.Id,
                    StreamId = science.Id,
                    AcademicSessionId = session.Id,
                    DisplayName = "Class 10 A - Science",
                    Capacity = 50,
                    IsActive = true
                }
            });

            await context.SaveChangesAsync();
        }

        // =====================================================
        // STUDENTS
        // =====================================================

        private static async Task SeedStudents(
            SchoolDbContext context)
        {
            if (await context.Students.AnyAsync())
                return;

            var class9 = await context.ClassRooms
                .FirstAsync(x => x.DisplayName.Contains("9"));

            var class10 = await context.ClassRooms
                .FirstAsync(x => x.DisplayName.Contains("10"));

            var general = await context.StudentCategories
                .FirstAsync(x => x.Name == "General");

            var obc = await context.StudentCategories
                .FirstAsync(x => x.Name == "OBC");

            // =================================================
            // STUDENT 1
            // =================================================

            var student1 = new Student
            {
                Id = Guid.NewGuid(),

                FirstName = "Aarav",
                LastName = "Sharma",

                DOB = new DateTime(2010, 5, 10),

                Gender = Gender.Male,

                BloodGroup = BloodGroup.OPositive,

                MobileNo = "9876543210",

                FatherName = "Rajesh Sharma",
                FatherMobile = "9876543201",

                MotherName = "Sunita Sharma",
                MotherMobile = "9876543202",

                AddressLine1 = "Civil Lines",
                District = "Prayagraj",
                State = "Uttar Pradesh",
                Pincode = "211001",

                StudentCategoryId = general.Id,

                ClassRoomId = class10.Id,

                AdmissionDate = DateTime.UtcNow,

                Status = StudentStatus.Active
            };

            student1.SetAdmissionNo("ADM001");

            // =================================================
            // STUDENT 2
            // =================================================

            var student2 = new Student
            {
                Id = Guid.NewGuid(),

                FirstName = "Ananya",
                LastName = "Verma",

                DOB = new DateTime(2011, 8, 15),

                Gender = Gender.Female,

                BloodGroup = BloodGroup.APositive,

                MobileNo = "9876543220",

                FatherName = "Suresh Verma",
                FatherMobile = "9876543221",

                MotherName = "Pooja Verma",
                MotherMobile = "9876543222",

                AddressLine1 = "George Town",
                District = "Prayagraj",
                State = "Uttar Pradesh",
                Pincode = "211002",

                StudentCategoryId = obc.Id,

                ClassRoomId = class9.Id,

                AdmissionDate = DateTime.UtcNow,

                Status = StudentStatus.Active
            };

            student2.SetAdmissionNo("ADM002");

            await context.Students.AddRangeAsync(student1, student2);

            await context.SaveChangesAsync();
        }

        // =====================================================
        // FEE TYPES
        // =====================================================

        private static async Task SeedFeeTypes(
            SchoolDbContext context)
        {
            if (await context.FeeTypes.AnyAsync())
                return;

            await context.FeeTypes.AddRangeAsync(new List<FeeType>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Tuition Fee"
                },

                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Admission Fee"
                },

                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Exam Fee"
                },

                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Annual Fee"
                }
            });

            await context.SaveChangesAsync();
        }

        // =====================================================
        // FEE STRUCTURES
        // =====================================================

        private static async Task SeedFeeStructures(
            SchoolDbContext context)
        {
            if (await context.FeeStructures.AnyAsync())
                return;

            var classrooms = await context.ClassRooms.ToListAsync();

            var feeTypes = await context.FeeTypes.ToListAsync();

            var monthly = await context.FeeFrequencies
                .FirstAsync(x => x.Name == "Monthly");

            var tuition = feeTypes.First(x => x.Name == "Tuition Fee");

            var annual = feeTypes.First(x => x.Name == "Annual Fee");

            var exam = feeTypes.First(x => x.Name == "Exam Fee");

            var structures = new List<FeeStructure>();

            foreach (var classroom in classrooms)
            {
                // =============================================
                // TUITION FEE
                // =============================================

                structures.Add(new FeeStructure
                {
                    Id = Guid.NewGuid(),

                    ClassRoomId = classroom.Id,

                    FeeTypeId = tuition.Id,

                    Amount = 1000,

                    FeeFrequencyId = monthly.Id,

                    Rules = new List<FeeRule>
                    {
                        new()
                        {
                            Id = Guid.NewGuid(),

                            RuleType = FeeRuleType.Monthly,

                            IsActive = true
                        }
                    }
                });

                // =============================================
                // EXAM FEE
                // =============================================

                structures.Add(new FeeStructure
                {
                    Id = Guid.NewGuid(),

                    ClassRoomId = classroom.Id,

                    FeeTypeId = exam.Id,

                    Amount = 500,

                    FeeFrequencyId = monthly.Id,

                    Rules = new List<FeeRule>
                    {
                        new()
                        {
                            Id = Guid.NewGuid(),

                            RuleType = FeeRuleType.FixedMonths,

                            IsActive = true,

                            Months = new List<FeeRuleMonth>
                            {
                                new()
                                {
                                    Id = Guid.NewGuid(),
                                    Month = Month.July
                                },

                                new()
                                {
                                    Id = Guid.NewGuid(),
                                    Month = Month.December
                                }
                            }
                        }
                    }
                });

                // =============================================
                // ANNUAL FEE
                // =============================================

                structures.Add(new FeeStructure
                {
                    Id = Guid.NewGuid(),

                    ClassRoomId = classroom.Id,

                    FeeTypeId = annual.Id,

                    Amount = 2000,

                    FeeFrequencyId = monthly.Id,

                    Rules = new List<FeeRule>
                    {
                        new()
                        {
                            Id = Guid.NewGuid(),

                            RuleType = FeeRuleType.Once,

                            IsActive = true
                        }
                    }
                });
            }

            await context.FeeStructures.AddRangeAsync(structures);

            await context.SaveChangesAsync();
        }

        // =====================================================
        // CONCESSIONS
        // =====================================================

        private static async Task SeedConcessions(
            SchoolDbContext context)
        {
            if (await context.ConcessionTypes.AnyAsync())
                return;

            await context.ConcessionTypes.AddRangeAsync(
                new List<ConcessionType>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Sibling",
                        Percentage = 10
                    },

                    new()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Staff",
                        Percentage = 50
                    },

                    new()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Merit",
                        Percentage = 25
                    }
                });

            await context.SaveChangesAsync();
        }

        // =====================================================
        // SETTINGS
        // =====================================================

        private static async Task SeedSettings(
            SchoolDbContext context)
        {
            if (await context.AppSettings.AnyAsync())
                return;

            await context.AppSettings.AddRangeAsync(
                new List<AppSetting>
                {
                    new()
                    {
                        Key = "FeeDueDays",
                        Value = "10"
                    },

                    new()
                    {
                        Key = "LateFeeGraceDays",
                        Value = "5"
                    }
                });

            await context.SaveChangesAsync();
        }
    }
}