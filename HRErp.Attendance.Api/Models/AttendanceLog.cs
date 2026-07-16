using HRErp.Shared.Common;

namespace HRErp.Attendance.Api.Models
{
    public enum AttendanceStatus { OnTime, Late, Absent, OnLeave }
    public class AttendanceLog : BaseEntity
    {
        public int EmployeeId { get; set; } // logis
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public double? CheckInLat { get; set; }
        public double? CheckInLng { get; set; }
        public double? CheckOutLat { get; set; }
        public double? CheckOutLng { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.OnTime;
    }
}