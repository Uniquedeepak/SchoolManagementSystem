using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;

namespace SMS.Application.Services
{
    public class AppSettingService
    {
        private readonly IUnitOfWork _uow;
        private readonly AcademicSessionService _sessionService;

        public AppSettingService(IUnitOfWork uow, AcademicSessionService sessionService)
        {
            _uow = uow;
            _sessionService = sessionService;
        }

        public async Task<string?> GetValueAsync(string key)
        {
            var session = await _sessionService.GetActiveSessionAsync();

            var setting = await _uow.Repository<AppSetting>()
                            .Query()
                            .FirstOrDefaultAsync(x =>
                                x.Key == key &&
                                x.AcademicSessionId == session.Id &&
                                x.IsActive)

                            ?? await _uow.Repository<AppSetting>()
                                .Query()
                                .FirstOrDefaultAsync(x =>
                                    x.Key == key &&
                                    x.AcademicSessionId == null &&
                                    x.IsActive);

            return setting?.Value;
        }

        public async Task<int> GetIntAsync(string key, int defaultValue = 0)
        {
            var value = await GetValueAsync(key);
            return int.TryParse(value, out var result) ? result : defaultValue;
        }
    }
}