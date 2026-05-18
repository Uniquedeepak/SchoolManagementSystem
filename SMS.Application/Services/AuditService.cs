using System.Text.Json;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using SMS.Shared.Models;

namespace SMS.Application.Services
{
    public class AuditService
    {
        private readonly IUnitOfWork _uow;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditService(
            IUnitOfWork uow,
            IHttpContextAccessor httpContextAccessor)
        {
            _uow = uow;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "SYSTEM";
        }

        public async Task LogAsync(
            string action,
            string entity,
            string entityId,
            object? oldData = null,
            object? newData = null)
        {
            try
            {
                var log = new AuditLog
                {
                    Id = Guid.NewGuid(),
                    UserId = GetCurrentUserId(),
                    Action = action,
                    Entity = entity,
                    EntityId = entityId,
                    Timestamp = DateTime.UtcNow,
                    OldValues = oldData != null ? JsonSerializer.Serialize(oldData) : null,
                    NewValues = newData != null ? JsonSerializer.Serialize(newData) : null
                };

                await _uow.Repository<AuditLog>().AddAsync(log);
                await _uow.SaveChangesAsync();
            }
            catch
            {
                // ❗ Never break main flow due to audit failure
                // In production: log to file/Serilog instead
            }
        }
    }
}