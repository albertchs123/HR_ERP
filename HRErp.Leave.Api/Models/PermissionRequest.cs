using HRErp.Shared.Common;
namespace HRErp.Leave.Api.Models
{
    public enum PermissionType { Sakit, UrusanKeluarga, DinasLuar, Lainnya }
    public class PermissionRequest : BaseEntity
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public PermissionType PermissionType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; } = "";
        public RequestStatus Status { get; set; }
        public int? ApprovedByUserId { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
    
}