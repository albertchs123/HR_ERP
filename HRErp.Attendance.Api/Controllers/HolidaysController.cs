using HRErp.Attendance.Api.Data;
using HRErp.Attendance.Api.Models;
using HRErp.Shared.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRErp.Attendance.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class HolidaysController : ControllerBase
    {
        private readonly AttendanceDbContext _db;
        public HolidaysController(AttendanceDbContext db) => _db = db;

        [Authorize(Policy = "AllRoles")]
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
        Ok(ApiResponse<object>.Ok(await _db.Holidays.OrderBy(h => h.Date).ToListAsync()));
        [Authorize(Policy = "AdminUp")]
        [HttpPost]
        public async Task<IActionResult> Create(Holiday dto)
        {
            _db.Holidays.Add(new Holiday { Date = dto.Date, Name = dto.Name });
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok(dto.Name, "Hari libur ditambahkan"));
        }
    }
}
