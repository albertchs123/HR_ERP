using HRErp.Leave.Api.Data;
using HRErp.Leave.Api.DTOs;
using HRErp.Leave.Api.Models;
using HRErp.Leave.Api.Services;
using HRErp.Shared.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRErp.Leave.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class PermissionRequestsController : ControllerBase
    {
        private readonly LeaveDbContext _db;
        private readonly EmployeeApiClient _employeeApi;
        public PermissionRequestsController(LeaveDbContext db, EmployeeApiClient employeeApi)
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
        [HttpPost]
        public async Task<IActionResult> Create(CreatePermissionRequestDto dto)
        {
            if (CurrentEmployeeId is null)
                return BadRequest(ApiResponse<string>.Fail("Akun ini belum terhubung ke data karyawan, tidak bisa mengajukan ijin"));

            var employeeId = CurrentEmployeeId.Value;

            var totalDays = (dto.EndDate.Date - dto.StartDate.Date).Days + 1;
            if (totalDays <= 0) return BadRequest(ApiResponse<string>.Fail("Tanggal tidak valid"));

            // Beda dengan LeaveRequestsController.Create: tidak ada cek/potong LeaveBalance sama sekali.

            var request = new PermissionRequest
            {
                EmployeeId = employeeId,
                PermissionType = dto.PermissionType,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                TotalDays = totalDays,
                Reason = dto.Reason,
                Status = RequestStatus.Pending
            };
            _db.PermissionRequests.Add(request);
            await _db.SaveChangesAsync();

            return Ok(ApiResponse<string>.Ok(request.Id.ToString(), "Pengajuan ijin terkirim, menunggu approval"));
        }

        [Authorize(Policy = "AllRoles")]
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine()
        {
            if (CurrentEmployeeId is null)
                return Ok(ApiResponse<object>.Ok(new List<object>()));

            var employeeId = CurrentEmployeeId.Value;

            var data = await _db.PermissionRequests
                .Where(r => r.EmployeeId == employeeId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new
                {
                    r.Id,
                    PermissionType = r.PermissionType.ToString(),
                    r.StartDate,
                    r.EndDate,
                    r.TotalDays,
                    r.Reason,
                    Status = r.Status.ToString()
                })
                .ToListAsync();
            return Ok(ApiResponse<object>.Ok(data));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            var pending = await _db.PermissionRequests
                .Where(r => r.Status == RequestStatus.Pending)
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();

            var result = new List<object>();
            foreach (var r in pending)
            {
                var emp = await _employeeApi.GetByIdAsync(r.EmployeeId, BearerToken);
                result.Add(new
                {
                    r.Id,
                    EmployeeName = emp?.FullName ?? $"(EmployeeId {r.EmployeeId})",
                    DepartmentName = emp?.DepartmentName ?? "-",
                    PermissionType = r.PermissionType.ToString(),
                    r.StartDate,
                    r.EndDate,
                    r.TotalDays,
                    r.Reason
                });
            }
            return Ok(ApiResponse<object>.Ok(result));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpPut("{id:int}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _db.PermissionRequests.FindAsync(id);
            if (request is null) return NotFound(ApiResponse<string>.Fail("Pengajuan tidak ditemukan"));
            if (request.Status != RequestStatus.Pending) return BadRequest(ApiResponse<string>.Fail("Sudah diproses sebelumnya"));

            // Beda dengan LeaveRequestsController.Approve: tidak ada update LeaveBalance.Used di sini.

            request.Status = RequestStatus.Approved;
            request.ApprovedByUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            request.ApprovedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok("OK", "Ijin disetujui"));
        }

        [Authorize(Policy = "AdminUp")]
        [HttpPut("{id:int}/reject")]
        public async Task<IActionResult> Reject(int id, RejectDto dto)
        {
            var request = await _db.PermissionRequests.FindAsync(id);
            if (request is null) return NotFound(ApiResponse<string>.Fail("Pengajuan tidak ditemukan"));
            if (request.Status != RequestStatus.Pending) return BadRequest(ApiResponse<string>.Fail("Sudah diproses sebelumnya"));

            request.Status = RequestStatus.Rejected;
            request.ApprovedByUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            request.ApprovedAt = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(dto.Reason)) request.Reason += $" [Ditolak: {dto.Reason}]";

            await _db.SaveChangesAsync();
            return Ok(ApiResponse<string>.Ok("OK", "Ijin ditolak"));
        }
    }
}