using HRErp.Shared.Common;

namespace HRErp.Leave.Api.Models
{
    public class LeaveType : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int DefaultQuotaPerYear { get; set; }
    }
}