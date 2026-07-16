using HRErp.Shared.Common;

namespace HRErp.Identity.Api.Models
{
    public class RefreshToken : BaseEntity
    {
        public int UserId { get; set; }
        public User? User { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; } = false;
    }
}
