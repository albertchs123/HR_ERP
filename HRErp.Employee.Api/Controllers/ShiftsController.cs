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
    public class ShiftsController : ControllerBase
    {
        private readonly EmployeeDbContext _db;
        public ShiftsController(EmployeeDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ShiftDto>>>> GetAll()
        {
            var data = await _db.Shifts
            .Select(d => new ShiftDto(d.Id, d.Name, d.StartTime, d.EndTime))
            .ToListAsync();
            return Ok(ApiResponse<List<ShiftDto>>.Ok(data));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<ShiftDto>>> GetById(int id)
        {
            var d = await _db.Shifts.FirstOrDefaultAsync(x => x.Id == id);
            if (d is null) return NotFound(ApiResponse<ShiftDto>.Fail("Shift tidak ditemukan"));
            return Ok(ApiResponse<ShiftDto>.Ok(new ShiftDto(d.Id, d.Name, d.StartTime, d.EndTime)));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ShiftDto>>> Create(CreateShiftDto dto)
        {
            var entity = new Shift { Name = dto.Name, StartTime = dto.StartTime, EndTime = dto.EndTime };
            _db.Shifts.Add(entity);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            ApiResponse<ShiftDto>.Ok(new ShiftDto(entity.Id, entity.Name, entity.StartTime, entity.EndTime), "Shift dibuat"));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(int id, UpdateShiftDto dto)
        {
            var entity = await _db.Shifts.FindAsync(id);
            if (entity is null) return NotFound(ApiResponse<string>.Fail("Shift tidak ditemukan"));
            entity.Name = dto.Name;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok(entity.Name, "Shift diperbarui"));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var entity = await _db.Shifts.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null) return NotFound(ApiResponse<string>.Fail("Shift tidak ditemukan"));
            _db.Shifts.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok(entity.Name, "Shift dihapus"));
        }

    }
}
