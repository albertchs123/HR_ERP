using HRErp.Attendance.Api.Data;
using HRErp.Attendance.Api.DTOs;
using HRErp.Attendance.Api.Models;
using HRErp.Attendance.Api.Services;
using HRErp.Shared.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace HRErp.Attendance.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class AttendanceLogsController : ControllerBase
    {
        private static readonly TimeSpan GracePeriod = TimeSpan.FromMinutes(15);
        private readonly AttendanceDbContext _db;
        private readonly EmployeeApiClient _employeeApi;
        public AttendanceLogsController(AttendanceDbContext db, EmployeeApiClient employeeApi)
        {
            _db = db;
            _employeeApi = employeeApi;
        }
        private int? CurrentEmployeeId
        {
            get
            {
                var raw = User.FindFirst("employeeId")?.Value;
                return int.TryParse(raw, out var id) ? id : null;
            }
        }
        private string BearerToken => Request.Headers.Authorization.ToString().Replace("Bearer ", "");

        [Authorize(Policy = "AllRoles")]
        [HttpPost("checkin")]
        public async Task<IActionResult> CheckIn(CheckInDto dto)
        {
            if (CurrentEmployeeId is null)
                return BadRequest(ApiResponse<string>.Fail("Akun ini belum terhubung ke data karyawan, tidak bisa mengajukan absebsi"));

            var employeeId = CurrentEmployeeId.Value;

            var today = DateTime.UtcNow.Date;
            var existing = await _db.AttendanceLogs.FirstOrDefaultAsync(a => a.EmployeeId == CurrentEmployeeId &&
            a.Date == today);
            if (existing is not null && existing.CheckInTime is not null)
                return BadRequest(ApiResponse<string>.Fail("Kamu sudah check-in hari ini"));
            var employee = await _employeeApi.GetByIdAsync(employeeId, BearerToken);
            var now = DateTime.UtcNow;
            var status = AttendanceStatus.OnTime;
            if (employee is not null && now.TimeOfDay > employee.ShiftStartTime.Add(GracePeriod))
                status = AttendanceStatus.Late;
            var log = existing ?? new AttendanceLog { EmployeeId = employeeId, Date = today };
            log.CheckInTime = now;
            log.CheckInLat = dto.Latitude;
            log.CheckInLng = dto.Longitude;
            log.Status = status;
            if (existing is null) _db.AttendanceLogs.Add(log);
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok(status.ToString(), $"Check-in berhasil ({status})"));
        }

        [Authorize(Policy = "AllRoles")]
        [HttpPost("checkout")]
        public async Task<IActionResult> CheckOut(CheckOutDto dto)
        {
            var today = DateTime.UtcNow.Date;
            var log = await _db.AttendanceLogs.FirstOrDefaultAsync(a => a.EmployeeId == CurrentEmployeeId && a.Date == today);
            if (log is null || log.CheckInTime is null)
                return BadRequest(ApiResponse<string>.Fail("Kamu belum check-in hari ini"));
            if (log.CheckOutTime is not null)
                return BadRequest(ApiResponse<string>.Fail("Kamu sudah check-out hari ini"));
            log.CheckOutTime = DateTime.UtcNow;
            log.CheckOutLat = dto.Latitude;
            log.CheckOutLng = dto.Longitude;
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok("OK", "Check-out berhasil"));
        }

        [Authorize(Policy = "AllRoles")]
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine([FromQuery] int? month, [FromQuery] int? year)
        {
            var y = year ?? DateTime.UtcNow.Year;
            var m = month ?? DateTime.UtcNow.Month;
            var data = await _db.AttendanceLogs
            .Where(a => a.EmployeeId == CurrentEmployeeId && a.Date.Year == y && a.Date.Month == m)
            .OrderByDescending(a => a.Date)
            .Select(a => new { a.Date, a.CheckInTime, a.CheckOutTime, Status = a.Status.ToString() })
            .ToListAsync();
            return Ok(ApiResponse<object>.Ok(data));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpGet("recap")]
        public async Task<IActionResult> GetRecap([FromQuery] DateTime? date)
        {
            var d = (date ?? DateTime.UtcNow).Date;
            var logs = await _db.AttendanceLogs.Where(a => a.Date == d).ToListAsync();
            var employees = await _employeeApi.GetAllAsync(BearerToken);
            var empDict = employees.ToDictionary(e => e.Id);
            var result = logs.Select(l => new
            {
                EmployeeName = empDict.TryGetValue(l.EmployeeId, out var e) ? e.FullName : $"(Id {l.EmployeeId})",
                DepartmentName = empDict.TryGetValue(l.EmployeeId, out var e2) ? e2.DepartmentName : "-",
                l.CheckInTime,
                l.CheckOutTime,
                Status = l.Status.ToString()
            }).ToList();
            return Ok(ApiResponse<object>.Ok(new
            {
                Date = d,
                TotalOnTime = logs.Count(x => x.Status == AttendanceStatus.OnTime),
                TotalLate = logs.Count(x => x.Status == AttendanceStatus.Late),
                Items = result
            }));
        }

    }
}
