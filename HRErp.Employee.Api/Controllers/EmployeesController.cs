using System.Security.Claims;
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
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeDbContext _db;
        public EmployeesController(EmployeeDbContext db) => _db = db;
        private static EmployeeDto ToDto(Models.Employee e) => new(
        e.Id, e.EmployeeCode, e.FullName, e.Gender, e.BirthDate, e.Address, e.Phone,
        e.DepartmentId, e.Department?.Name ?? "", e.PositionId, e.Position?.Name ?? "",
        e.ShiftId, e.Shift?.Name ?? "", e.Shift?.StartTime ?? TimeSpan.Zero, e.Shift?.EndTime ?? TimeSpan.Zero,
        e.JoinDate, e.Status.ToString(), e.UserId);

        [Authorize(Policy = "AdminUp")]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<EmployeeDto>>>> GetAll()
        {
            var data = await _db.Employees
            .Include(e => e.Department).Include(e => e.Position).Include(e => e.Shift)
            .Select(e => ToDto(e))
            .ToListAsync();
            return Ok(ApiResponse<List<EmployeeDto>>.Ok(data));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> GetById(int id)
        {
            var e = await _db.Employees.Include(x => x.Department).Include(x => x.Position).Include(x => x.Shift)
            .FirstOrDefaultAsync(x => x.Id == id);
            if (e is null) return NotFound(ApiResponse<EmployeeDto>.Fail("Karyawan tidak ditemukan"));
            return Ok(ApiResponse<EmployeeDto>.Ok(ToDto(e)));
        }

        // Dipakai oleh Blazor self-service & Flutter mobile: karyawan lihat profil sendiri.
        [HttpGet("me")]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> GetMyProfile()
        {
            var employeeIdClaim = User.FindFirst("employeeId")?.Value;
            if (string.IsNullOrEmpty(employeeIdClaim) || !int.TryParse(employeeIdClaim, out var employeeId))
                return BadRequest(ApiResponse<EmployeeDto>.Fail("Akun ini belum terhubung ke data karyawan"));
            var e = await _db.Employees.Include(x => x.Department).Include(x => x.Position).Include(x => x.Shift)
            .FirstOrDefaultAsync(x => x.Id == employeeId);
            if (e is null) return NotFound(ApiResponse<EmployeeDto>.Fail("Data karyawan tidak ditemukan"));
            return Ok(ApiResponse<EmployeeDto>.Ok(ToDto(e)));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> Create(CreateEmployeeDto dto)
        {
            if (await _db.Employees.AnyAsync(e => e.EmployeeCode == dto.EmployeeCode))
                return BadRequest(ApiResponse<EmployeeDto>.Fail("EmployeeCode sudah dipakai"));
            var entity = new Models.Employee
            {
                EmployeeCode = dto.EmployeeCode,
                FullName = dto.FullName,
                Gender = dto.Gender,
                BirthDate = dto.BirthDate,
                Address = dto.Address,
                Phone = dto.Phone,
                DepartmentId = dto.DepartmentId,
                PositionId = dto.PositionId,
                ShiftId = dto.ShiftId,
                JoinDate = dto.JoinDate,
                Status = EmployeeStatus.Active
            };
            _db.Employees.Add(entity);
            await _db.SaveChangesAsync();
            await _db.Entry(entity).Reference(x => x.Department).LoadAsync();
            await _db.Entry(entity).Reference(x => x.Position).LoadAsync();
            await _db.Entry(entity).Reference(x => x.Shift).LoadAsync();
            return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            ApiResponse<EmployeeDto>.Ok(ToDto(entity), "Karyawan dibuat"));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(int id, UpdateEmployeeDto dto)
        {
            var entity = await _db.Employees.FindAsync(id);
            if (entity is null) return NotFound(ApiResponse<string>.Fail("Karyawan tidak ditemukan"));
            entity.FullName = dto.FullName;
            entity.Gender = dto.Gender;
            entity.BirthDate = dto.BirthDate;
            entity.Address = dto.Address;
            entity.Phone = dto.Phone;
            entity.DepartmentId = dto.DepartmentId;
            entity.PositionId = dto.PositionId;
            entity.ShiftId = dto.ShiftId;
            entity.Status = Enum.Parse<EmployeeStatus>(dto.Status);
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok(entity.FullName, "Karyawan diperbarui"));
        }

        // Dipanggil Identity.Api (server-to-server) setelah akun login berhasil dibuat, untuk menautkan UserId.
        [Authorize(Policy = "AdminUp")]
        [HttpPost("{id:int}/link-user")]
        public async Task<ActionResult<ApiResponse<string>>> LinkUser(int id, LinkUserDto dto)
        {
            var entity = await _db.Employees.FindAsync(id);
            if (entity is null) return NotFound(ApiResponse<string>.Fail("Karyawan tidak ditemukan"));
            entity.UserId = dto.UserId;
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok("OK", "Akun berhasil ditautkan ke data karyawan"));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var entity = await _db.Employees.FindAsync(id);
            if (entity is null) return NotFound(ApiResponse<string>.Fail("Karyawan tidak ditemukan"));
            _db.Employees.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok(entity.FullName, "Karyawan dihapus"));
        }

    }
}
