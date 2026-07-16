using HRErp.Leave.Api.Models;

namespace HRErp.Leave.Api.DTOs
{
    public record CreateLeaveRequestDto(int LeaveTypeId, DateTime StartDate, DateTime EndDate, string Reason);
    public record RejectDto(string? Reason);
    public record CreatePermissionRequestDto(PermissionType PermissionType, DateTime StartDate, DateTime EndDate,string Reason);
}
