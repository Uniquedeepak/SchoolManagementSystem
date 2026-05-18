using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Shared.Constants;

namespace SMS.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentTransportController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public StudentTransportController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpPost]
        public async Task<IActionResult> Assign(StudentTransport model)
        {
            model.Id = Guid.NewGuid();

            await _uow.Repository<StudentTransport>().AddAsync(model);
            await _uow.CommitAsync();

            return Ok(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _uow.Repository<StudentTransport>().Query().ToListAsync());
        }
    }
}