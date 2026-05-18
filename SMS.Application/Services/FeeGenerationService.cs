using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;

namespace SMS.Application.Services
{
    public class FeeGenerationService
    {
        private readonly IUnitOfWork _uow;
        private readonly FeeCalculationEngine _feeEngine;
        private readonly AppSettingService _settings;
        private readonly FeeRuleEngine _ruleEngine;

        public FeeGenerationService(
            IUnitOfWork uow,
            FeeCalculationEngine feeEngine,
            AppSettingService settings,
            FeeRuleEngine ruleEngine)
        {
            _uow = uow;
            _feeEngine = feeEngine;
            _settings = settings;
            _ruleEngine = ruleEngine;
        }

        public async Task GenerateMonthlyFeesAsync(DateTime forMonth)
        {
            await _uow.BeginTransactionAsync();

            try
            {
                var monthStart = new DateTime(forMonth.Year, forMonth.Month, 1);
                var dueDays = await _settings.GetIntAsync("FeeDueDays", 10);

                // ================= STUDENTS =================

                var students = await _uow.Repository<Student>()
                    .Query()
                    .AsNoTracking()
                    .Include(x => x.StudentTransport)
                        .ThenInclude(x => x.TransportRoute)
                    .Include(x => x.StudentCategory)
                    .ToListAsync();

                if (!students.Any())
                    return;

                var studentIds = students.Select(x => x.Id).ToList();

                // ================= FEE STRUCTURES =================

                var feeStructures = await _uow.Repository<FeeStructure>()
                    .Query()
                    .AsNoTracking()
                    .Include(x => x.FeeType)
                    .Include(x => x.FeeFrequency)
                    .Include(x => x.Rules)
                        .ThenInclude(r => r.Months)
                    .ToListAsync();

                var feeStructureMap = feeStructures
                    .GroupBy(x => x.ClassRoomId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                // ================= CONCESSIONS =================

                var allConcessions = await _uow.Repository<StudentConcession>()
                    .Query()
                    .AsNoTracking()
                    .Include(x => x.ConcessionType)
                    .Where(x => studentIds.Contains(x.StudentId) && x.IsActive)
                    .ToListAsync();

                var concessionMap = allConcessions
                    .GroupBy(x => x.StudentId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                // ================= EXISTING DEMANDS =================

                var existingDemands = await _uow.Repository<FeeDemand>()
                    .Query()
                    .Include(x => x.Details)
                    .Where(x => x.Month == monthStart)
                    .ToListAsync();

                var demandMap = existingDemands
                    .ToDictionary(x => x.StudentId, x => x);

                var newDemands = new List<FeeDemand>();

                // ================= PROCESS =================

                foreach (var student in students)
                {
                    if (!feeStructureMap.TryGetValue(student.ClassRoomId, out var classFees))
                        continue;

                    var applicableFees = classFees
                        .Where(x => _ruleEngine.IsApplicable(x, monthStart))
                        .ToList();

                    if (!applicableFees.Any())
                        continue;

                    concessionMap.TryGetValue(student.Id, out var concessions);

                    FeeDemand demand;

                    // ================= EXISTING DEMAND =================

                    if (demandMap.TryGetValue(student.Id, out demand))
                    {
                        if (demand.IsPaid)
                            continue;

                        // IMPORTANT FIX:
                        // Hard delete child rows from DB to avoid tracking conflicts
                        var oldDetails = demand.Details.ToList();

                        if (oldDetails.Any())
                        {
                            _uow.Repository<FeeDemandDetail>()
                                .RemoveRange(oldDetails);

                            demand.Details.Clear();
                        }
                    }
                    else
                    {
                        demand = new FeeDemand
                        {
                            Id = Guid.NewGuid(),
                            StudentId = student.Id,
                            Month = monthStart,
                            DueDate = monthStart.AddDays(dueDays).Date,
                            IsPaid = false,
                            Details = new List<FeeDemandDetail>()
                        };

                        newDemands.Add(demand);
                    }

                    // ================= REBUILD DETAILS =================

                    demand.Details.Clear();

                    foreach (var fee in applicableFees)
                    {
                        demand.Details.Add(new FeeDemandDetail
                        {
                            Id = Guid.NewGuid(),
                            FeeDemandId = demand.Id,
                            FeeHead = fee.FeeType.Name,
                            Amount = fee.Amount
                        });
                    }

                    var transport = student.StudentTransport;

                    if (transport?.IsActive == true &&
                        transport.TransportRoute != null)
                    {
                        demand.Details.Add(new FeeDemandDetail
                        {
                            Id = Guid.NewGuid(),
                            FeeDemandId = demand.Id,
                            FeeHead = $"Transport Fee: {transport.TransportRoute.RouteName}",
                            Amount = transport.TransportRoute.MonthlyCharge
                        });
                    }

                    // ================= TOTALS =================

                    var baseAmount = demand.Details.Sum(x => x.Amount);

                    var concessionAmount = _feeEngine.CalculateConcessionOnly(
                        student,
                        baseAmount,
                        concessions ?? new List<StudentConcession>());

                    demand.TotalAmount = baseAmount;
                    demand.ConcessionAmount = concessionAmount;
                    demand.NetPayable = baseAmount - concessionAmount;
                }

                // ================= SAVE NEW DEMANDS =================

                if (newDemands.Any())
                {
                    await _uow.Repository<FeeDemand>()
                        .AddRangeAsync(newDemands);
                }

                await _uow.CommitAsync();
            }
            catch
            {
                await _uow.RollbackAsync();
                throw;
            }
        }
    }
}