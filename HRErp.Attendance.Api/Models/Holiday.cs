using HRErp.Shared.Common;
namespace HRErp.Attendance.Api.Models
{
    public class Holiday : BaseEntity
    {
        public DateTime Date { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}