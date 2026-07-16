using HRErp.Shared.Common;

namespace HRErp.Employee.Api.Models
{
    public class Position : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; } // 1 = staff, 2 = supervisor, 3 = manager, dst
    }
}
