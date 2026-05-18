using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SMS.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Application.Schedular
{
    public class MonthlyFeeScheduler : BackgroundService
    {
        private readonly IServiceProvider _provider;

        public MonthlyFeeScheduler(IServiceProvider provider)
        {
            _provider = provider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    if (DateTime.Now.Day == 1)
                    {
                        using var scope = _provider.CreateScope();
                        var service = scope.ServiceProvider.GetRequiredService<FeeGenerationService>();

                        var startMonth = new DateTime(2026, 4, 1);
                        var endMonth = new DateTime(2027, 3, 1);

                        for (var month = startMonth; month <= endMonth; month = month.AddMonths(1))
                        {
                            await service.GenerateMonthlyFeesAsync(month);
                        }
                    }

                    await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
                }
            }
        }
    }
}
