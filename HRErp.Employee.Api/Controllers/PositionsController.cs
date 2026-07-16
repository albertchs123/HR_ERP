using HRErp.Employee.Api.Data;
using HRErp.Employee.Api.DTOs;
using HRErp.Employee.Api.Models;
using HRErp.Shared.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRErp.Employee.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize(Policy = "AllRoles")]
    public class PositionsController : ControllerBase
    {
        private readonly EmployeeDbContext _db;
        public PositionsController(EmployeeDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<PositionDto>>>> GetAll()
        {
            var data = await _db.Positions
            .Select(d => new PositionDto(d.Id, d.Name, d.Level))
            .ToListAsync();
            return Ok(ApiResponse<List<PositionDto>>.Ok(data));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<PositionDto>>> GetById(int id)
        {
            var d = await _db.Positions.FirstOrDefaultAsync(x => x.Id == id);
            if (d is null) return NotFound(ApiResponse<PositionDto>.Fail("Position tidak ditemukan"));
            return Ok(ApiResponse<PositionDto>.Ok(new PositionDto(d.Id, d.Name, d.Level)));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<PositionDto>>> Create(CreatePositionDto dto)
        {
            var entity = new Position { Name = dto.Name, Level = dto.Level };
            _db.Positions.Add(entity);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            ApiResponse<PositionDto>.Ok(new PositionDto(entity.Id, entity.Name, entity.Level), "Position dibuat"));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(int id, UpdatePositionDto dto)
        {
            var entity = await _db.Positions.FindAsync(id);
            if (entity is null) return NotFound(ApiResponse<string>.Fail("Position tidak ditemukan"));
            entity.Name = dto.Name;
            entity.Level = dto.Level;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok(entity.Name, "Position diperbarui"));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var entity = await _db.Positions.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null) return NotFound(ApiResponse<string>.Fail("Position tidak ditemukan"));
            _db.Positions.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok(entity.Name, "Position dihapus"));
        }

    }
}
