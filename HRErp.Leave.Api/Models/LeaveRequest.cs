using HRErp.Shared.Common;
namespace HRErp.Leave.Api.Models
{
    public enum RequestStatus { Pending, Approved, Rejected }
    public class LeaveRequest : BaseEntity
    {
        public int EmployeeId { get; set; } // logis
        public int LeaveTypeId { get; set; }
        public LeaveType? LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; } = string.Empty;
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public int? ApprovedByUserId { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }
}