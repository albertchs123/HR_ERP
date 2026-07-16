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
    public class DepartmentsController : ControllerBase
    {
        private readonly EmployeeDbContext _db;
        public DepartmentsController(EmployeeDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<DepartmentDto>>>> GetAll()
        {
            var data = await _db.Departments
            .Select(d => new DepartmentDto(d.Id, d.Code, d.Name, d.Employees.Count))
            .ToListAsync();
            return Ok(ApiResponse<List<DepartmentDto>>.Ok(data));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<DepartmentDto>>> GetById(int id)
        {
            var d = await _db.Departments.Include(x => x.Employees).FirstOrDefaultAsync(x => x.Id == id);
            if (d is null) return NotFound(ApiResponse<DepartmentDto>.Fail("Department tidak ditemukan"));
            return Ok(ApiResponse<DepartmentDto>.Ok(new DepartmentDto(d.Id, d.Code, d.Name, d.Employees.Count)));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<DepartmentDto>>> Create(CreateDepartmentDto dto)
        {
            if (await _db.Departments.AnyAsync(d => d.Code == dto.Code))
                return BadRequest(ApiResponse<DepartmentDto>.Fail("Code sudah dipakai"));
            var entity = new Department { Code = dto.Code, Name = dto.Name };
            _db.Departments.Add(entity);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            ApiResponse<DepartmentDto>.Ok(new DepartmentDto(entity.Id, entity.Code, entity.Name, 0), "Department dibuat"));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(int id, UpdateDepartmentDto dto)
        {
            var entity = await _db.Departments.FindAsync(id);
            if (entity is null) return NotFound(ApiResponse<string>.Fail("Department tidak ditemukan"));
            entity.Code = dto.Code;
            entity.Name = dto.Name;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok(entity.Name, "Department diperbarui"));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var entity = await _db.Departments.Include(x => x.Employees).FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null) return NotFound(ApiResponse<string>.Fail("Department tidak ditemukan"));
            if (entity.Employees.Count > 0)
                return BadRequest(ApiResponse<string>.Fail("Tidak bisa hapus, masih ada karyawan di department ini"));
            _db.Departments.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok(entity.Name, "Department dihapus"));
        }
    }
}
