using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;

namespace SMS.Application.Services
{
    public class DashboardService
    {
        private readonly IUnitOfWork _uow;

        public DashboardService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // ================= MONTHLY COLLECTION =================
        public async Task<decimal> GetMonthlyCollectionAsync(int month, int year)
        {
            var query = _uow.Repository<FeeCollection>().Query();

            var total = await query
                .Where(x => x.PaidDate.Month == month &&
                            x.PaidDate.Year == year)
                .SumAsync(x => (decimal?)x.PaidAmount);

            return total ?? 0;
        }

        // ================= DEFAULTERS =================
        public async Task<int> GetDefaultersCountAsync()
        {
            var query = _uow.Repository<FeeDemand>().Query();

            return await query.CountAsync(x => !x.IsPaid);
        }

        // ================= MONTHLY TREND =================
        public async Task<List<MonthlyTrendDto>> GetMonthlyTrendAsync()
        {
            var query = _uow.Repository<FeeCollection>().Query();

            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-5);

            var data = await query
                .Where(x => x.PaidDate >= sixMonthsAgo)
                .GroupBy(x => new { x.PaidDate.Year, x.PaidDate.Month })
                .Select(g => new MonthlyTrendDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Total = g.Sum(x => x.PaidAmount)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            return data;
        }

        // ================= OUTSTANDING =================
        public async Task<decimal> GetTotalOutstandingAsync()
        {
            var query = _uow.Repository<FeeDemand>().Query();

            var total = await query
                .Where(x => !x.IsPaid)
                .SumAsync(x => (decimal?)x.NetPayable);

            return total ?? 0;
        }
    }
}