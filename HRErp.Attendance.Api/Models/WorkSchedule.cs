using HRErp.Shared.Common;
namespace HRErp.Attendance.Api.Models
{
    public class WorkSchedule : BaseEntity
    {
        public int EmployeeId { get; set; } // logis
        public int ShiftId { get; set; } // logis
        public DateTime Date { get; set; }
    }
}
