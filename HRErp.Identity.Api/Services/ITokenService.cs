using HRErp.Identity.Api.Models;
namespace HRErp.Identity.Api.Services
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
    }
}