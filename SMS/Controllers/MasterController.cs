using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces;
using SMS.Domain.Extensions;
using SMS.Shared.Constants;

namespace SMS.API.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    [ApiController]
    [Route("api/master/[controller]")]
    public class MasterController<TEntity, TKey> : ControllerBase
        where TEntity : class
    {
        protected readonly IUnitOfWork _uow;

        public MasterController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpGet]
        public virtual async Task<IActionResult> GetAll([FromQuery] string? sortBy = null,[FromQuery] string sortOrder = "asc")
        {
            var data = await _uow.Repository<TEntity>()
                .Query()
                .ApplySorting(
                    sortBy,
                    sortOrder)
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("{id}")]
        public virtual async Task<IActionResult> GetById(TKey id)
        {
            var data = await _uow.Repository<TEntity>()
                .Query()
                .FirstOrDefaultAsync(x =>
                    EF.Property<TKey>(x, "Id")!.Equals(id));

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Create(TEntity entity)
        {
            var prop = entity.GetType().GetProperty("Id");

            // Auto-generate Guid only if Id type is Guid
            if (prop != null &&
                prop.PropertyType == typeof(Guid))
            {
                var currentValue = prop.GetValue(entity);

                if (currentValue == null ||
                    (Guid)currentValue == Guid.Empty)
                {
                    prop.SetValue(entity, Guid.NewGuid());
                }
            }

            await _uow.Repository<TEntity>().AddAsync(entity);
            await _uow.CommitAsync();

            return Ok(entity);
        }

        [HttpPut("{id}")]
        public virtual async Task<IActionResult> Update(TKey id, TEntity entity)
        {
            var existing = await _uow.Repository<TEntity>()
                .Query()
                .FirstOrDefaultAsync(x =>
                    EF.Property<TKey>(x, "Id")!.Equals(id));

            if (existing == null)
                return NotFound();

            // Keep original Id
            typeof(TEntity).GetProperty("Id")
                ?.SetValue(existing, id);

            var properties = typeof(TEntity).GetProperties()
                .Where(p =>
                    p.CanRead &&
                    p.CanWrite &&
                    p.Name != "Id");

            foreach (var property in properties)
            {
                var newValue = property.GetValue(entity);
                property.SetValue(existing, newValue);
            }

            await _uow.CommitAsync();

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> Delete(TKey id)
        {
            var entity = await _uow.Repository<TEntity>()
                .Query()
                .FirstOrDefaultAsync(x =>
                    EF.Property<TKey>(x, "Id")!.Equals(id));

            if (entity == null)
                return NotFound();

            _uow.Repository<TEntity>().Remove(entity);
            await _uow.CommitAsync();

            return Ok("Deleted");
        }
    }
}