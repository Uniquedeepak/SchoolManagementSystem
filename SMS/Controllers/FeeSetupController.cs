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
    public class FeeSetupController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public FeeSetupController(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        // ================= FEE TYPE =================
        [HttpPost("fee-type")]
        public async Task<IActionResult> CreateFeeType([FromBody] FeeTypeDto dto)
        {
            var entity = _mapper.Map<FeeType>(dto);
            entity.Id = Guid.NewGuid();

            await _uow.FeeTypes.AddAsync(entity);
            await _uow.CommitAsync();

            return Ok(_mapper.Map<FeeTypeDto>(entity));
        }

        [HttpGet("fee-type")]
        public async Task<IActionResult> GetFeeTypes()
        {
            var data = await _uow.FeeTypes
                .QueryAsNoTracking()
                .ToListAsync();

            return Ok(_mapper.Map<List<FeeTypeDto>>(data));
        }

        // UPDATE Fee Type
        [HttpPut("fee-type/{id}")]
        public async Task<IActionResult> UpdateFeeType(Guid id, [FromBody] FeeTypeDto dto)
        {
            var entity = await _uow.FeeTypes.GetByIdAsync(id);
            if (entity == null)
                return NotFound("Fee Type not found");

            _mapper.Map(dto, entity);

            _uow.FeeTypes.Update(entity);
            await _uow.CommitAsync();

            return Ok(_mapper.Map<FeeTypeDto>(entity));
        }

        // DELETE Fee Type
        [HttpDelete("fee-type/{id}")]
        public async Task<IActionResult> DeleteFeeType(Guid id)
        {
            var entity = await _uow.FeeTypes.GetByIdAsync(id);
            if (entity == null)
                return NotFound("Fee Type not found");

            _uow.FeeTypes.Remove(entity);
            await _uow.CommitAsync();

            return Ok(new { message = "Fee Type deleted successfully" });
        }

        // ================= FEE STRUCTURE =================
        [HttpPost("fee-structure")]
        public async Task<IActionResult> CreateStructure([FromBody] FeeStructureDto dto)
        {
            var entity = _mapper.Map<FeeStructure>(dto);
            entity.Id = Guid.NewGuid();

            await _uow.FeeStructures.AddAsync(entity);
            await _uow.CommitAsync();

            return Ok(new ApiResponse<FeeStructureDto>
            {
                Success = true,
                Message = "Created successfully",
                Data = _mapper.Map<FeeStructureDto>(entity)
            });
        }

        [HttpGet("fee-structure")]
        public async Task<IActionResult> GetStructures()
        {
            var data = await _uow.FeeStructures
                .QueryAsNoTracking()
                .Include(x => x.ClassRoom)
                .Include(x => x.FeeType)
                .ToListAsync();

            return Ok(_mapper.Map<List<FeeStructureDto>>(data));
        }
        // UPDATE Fee Structure
        [HttpPut("fee-structure/{id}")]
        public async Task<IActionResult> UpdateStructure(Guid id, [FromBody] FeeStructureDto dto)
        {
            var entity = await _uow.FeeStructures.GetByIdAsync(id);
            if (entity == null)
                return NotFound("Fee Structure not found");

            _mapper.Map(dto, entity);

            _uow.FeeStructures.Update(entity);
            await _uow.CommitAsync();

            return Ok(new ApiResponse<FeeStructureDto>
            {
                Success = true,
                Message = "Updated successfully",
                Data = _mapper.Map<FeeStructureDto>(entity)
            });
        }

        // DELETE Fee Structure
        [HttpDelete("fee-structure/{id}")]
        public async Task<IActionResult> DeleteStructure(Guid id)
        {
            var entity = await _uow.FeeStructures.GetByIdAsync(id);
            if (entity == null)
                return NotFound("Fee Structure not found");

            _uow.FeeStructures.Remove(entity);
            await _uow.CommitAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Deleted successfully"
            });
        }
    }
}