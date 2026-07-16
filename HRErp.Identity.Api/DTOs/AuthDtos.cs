using HRErp.Identity.Api.Models;

namespace HRErp.Identity.Api.DTOs
{
    public record RegisterRequestDto(string Username, string Email, string Password);
    public record LoginRequestDto(string Username, string Password);
    public record CreateUserByAdminDto(string Username, string Email, string Password, string RoleName, int? EmployeeId);
    public record AuthResponseDto(string AccessToken, string RefreshToken, DateTime ExpiresAt, string Username, string Role);
    public record RefreshRequestDto(string RefreshToken);
    public record CreatedUserDto(int Id, string Username);
}
