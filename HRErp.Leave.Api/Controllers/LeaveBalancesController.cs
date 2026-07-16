using HRErp.Leave.Api.Data;
using HRErp.Leave.Api.Models;
using HRErp.Shared.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRErp.Leave.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize(Policy = "AllRoles")]
    public class LeaveBalancesController : ControllerBase
    {
        private readonly LeaveDbContext _db;
        public LeaveBalancesController(LeaveDbContext db) => _db = db;
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine()
        {
            var employeeId = int.Parse(User.FindFirst("employeeId")!.Value);
            var year = DateTime.UtcNow.Year;
            var leaveTypes = await _db.LeaveTypes.ToListAsync();
            var result = new List<object>();
            foreach (var lt in leaveTypes)
            {
                var balance = await _db.LeaveBalances
                .FirstOrDefaultAsync(b => b.EmployeeId == employeeId && b.LeaveTypeId == lt.Id && b.Year == year);
                if (balance is null)
                {
                    balance = new LeaveBalance
                    {
                        EmployeeId = employeeId,
                        LeaveTypeId = lt.Id,
                        Year = year,
                        Quota = lt.DefaultQuotaPerYear,
                        Used = 0
                    };
                    _db.LeaveBalances.Add(balance);
                    await _db.SaveChangesAsync();
                }
                result.Add(new { lt.Id, lt.Name, balance.Quota, balance.Used, Remaining = balance.Quota - balance.Used }
                );
            }
            return Ok(ApiResponse<object>.Ok(result));
        }
    }
}
