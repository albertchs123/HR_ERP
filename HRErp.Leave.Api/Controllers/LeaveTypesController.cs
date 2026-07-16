using HRErp.Leave.Api.Data;
using HRErp.Shared.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRErp.Leave.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize(Policy = "AllRoles")]
    public class LeaveTypesController : ControllerBase
    {
        private readonly LeaveDbContext _db;
        public LeaveTypesController(LeaveDbContext db) => _db = db;
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _db.LeaveTypes.Select(t => new { t.Id, t.Name, t.DefaultQuotaPerYear }).ToListAsync();
            return Ok(ApiResponse<object>.Ok(data));
        }
    }
}
