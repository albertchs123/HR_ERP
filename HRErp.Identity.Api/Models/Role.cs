using HRErp.Shared.Common;

namespace HRErp.Identity.Api.Models
{
    public class Role : BaseEntity
    {
        public string Name { get; set; } = string.Empty; // SuperAdmin, Admin, Employee
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
