using HRErp.Shared.Common;
namespace HRErp.Leave.Api.Models
{
    public class LeaveBalance : BaseEntity
    {
        public int EmployeeId { get; set; } // logis
        public int LeaveTypeId { get; set; }
        public LeaveType? LeaveType { get; set; }
        public int Year { get; set; }
        public int Quota { get; set; }
        public int Used { get; set; }
    }
}