using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Fee;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Shared.Constants;
using SMS.Shared.Models;

namespace SMS.API.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    [Route("api/[controller]")]
    [ApiController]
    public class LateFeeRuleController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public LateFeeRuleController(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        // ================= CREATE =================
        [HttpPost]
        public async Task<IActionResult> Create(LateFeeRuleDto dto)
        {
            var entity = _mapper.Map<LateFeeRule>(dto);
            entity.Id = Guid.NewGuid();

            await _uow.Repository<LateFeeRule>().AddAsync(entity);
            await _uow.CommitAsync();

            return Ok(_mapper.Map<LateFeeRuleDto>(entity));
        }

        // ================= GET ALL =================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _uow.Repository<LateFeeRule>()
                .QueryAsNoTracking()
                .ToListAsync();

            return Ok(_mapper.Map<List<LateFeeRuleDto>>(data));
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, LateFeeRuleDto dto)
        {
            var entity = await _uow.LateFeeRules.GetByIdAsync(id);
            if (entity == null)
                return NotFound("Fee Structure not found");

            _mapper.Map(dto, entity);

            _uow.LateFeeRules.Update(entity);
            await _uow.CommitAsync();

            return Ok(new ApiResponse<LateFeeRuleDto>
            {
                Success = true,
                Message = "Updated successfully",
                Data = _mapper.Map<LateFeeRuleDto>(entity)
            });
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var repo = _uow.Repository<LateFeeRule>();

            var entity = await repo.Query()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                return NotFound("Late fee rule not found");

            repo.Remove(entity);
            await _uow.CommitAsync();

            return Ok(new
            {
                success = true,
                message = "Deleted successfully"
            });
        }
    }
}