using HRErp.Shared.Common;

namespace HRErp.Employee.Api.Models
{
    public enum EmployeeStatus { Active, OnLeave, Resigned }
    public class Employee : BaseEntity
    {
        public int? UserId { get; set; } // logis, mengacu ke HRErp.Identity.Api
        public string EmployeeCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public int PositionId { get; set; }
        public Position? Position { get; set; }
        public int ShiftId { get; set; }
        public Shift? Shift { get; set; }
        public DateTime JoinDate { get; set; }
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
    }
}
