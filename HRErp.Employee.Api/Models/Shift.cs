using HRErp.Shared.Common;

namespace HRErp.Employee.Api.Models
{
    public class Shift : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
