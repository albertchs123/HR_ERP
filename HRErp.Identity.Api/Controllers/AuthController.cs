using BCrypt.Net;
using HRErp.Identity.Api.Data;
using HRErp.Identity.Api.DTOs;
using HRErp.Identity.Api.Models;
using HRErp.Identity.Api.Services;
using HRErp.Shared.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRErp.Identity.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IdentityDbContext _db;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _config;
        public AuthController(IdentityDbContext db, ITokenService tokenService, IConfiguration config)
        {
            _db = db;
            _tokenService = tokenService;
            _config = config;
        }
        // Register publik hanya untuk role Employee (self-service).
        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(RegisterRequestDto dto)
        {
            if (await _db.Users.AnyAsync(u => u.Username == dto.Username || u.Email == dto.Email))
                return BadRequest(ApiResponse<AuthResponseDto>.Fail("Username atau email sudah dipakai"));
            var employeeRole = await _db.Roles.FirstAsync(r => r.Name == "Employee");
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RoleId = employeeRole.Id,
                IsActive = true
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return await IssueTokenResponse(user, employeeRole.Name);
        }
        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(LoginRequestDto dto)
        {
            var user = await _db.Users.Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (user is null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Username atau password salah"));
            return await IssueTokenResponse(user, user.Role!.Name);
        }
        [HttpPost("refresh")]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Refresh(RefreshRequestDto dto)
        {
            var stored = await _db.RefreshTokens
            .Include(rt => rt.User).ThenInclude(u => u!.Role)
            .FirstOrDefaultAsync(rt => rt.Token == dto.RefreshToken && !rt.IsRevoked);
            if (stored is null || stored.ExpiresAt < DateTime.UtcNow)
                return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Refresh token tidak valid/kadaluarsa"));
            stored.IsRevoked = true; // rotate: token lama dimatikan setelah dipakai
            await _db.SaveChangesAsync();
            return await IssueTokenResponse(stored.User!, stored.User!.Role!.Name);
        }
        // Hanya Admin ke atas yang boleh membuat user dengan role tertentu (mis. Admin, atau Employee utk karyawan baru).
        [Authorize(Policy = "AdminUp")]
        [HttpPost("create-user")]
        public async Task<ActionResult<ApiResponse<string>>> CreateUserByAdmin(CreateUserByAdminDto dto)
        {
            var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == dto.RoleName);
            if (role is null) return BadRequest(ApiResponse<string>.Fail("Role tidak ditemukan"));
            // Hanya SuperAdmin yang boleh membuat sesama SuperAdmin.
            var callerRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            if (role.Name == "SuperAdmin" && callerRole != "SuperAdmin")
                return Forbid();
            if (await _db.Users.AnyAsync(u => u.Username == dto.Username || u.Email == dto.Email))
                return BadRequest(ApiResponse<AuthResponseDto>.Fail("Username atau email sudah dipakai"));
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RoleId = role.Id,
                EmployeeId = dto.EmployeeId,
                IsActive = true
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Ok(ApiResponse<CreatedUserDto>.Ok(new CreatedUserDto(user.Id, user.Username), "User berhasil dibuat"));
        }
        private async Task<ActionResult<ApiResponse<AuthResponseDto>>> IssueTokenResponse(User user, string roleName)
        {
            user.Role ??= await _db.Roles.FindAsync(user.RoleId);
            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();
            _db.RefreshTokens.Add(new RefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(double.Parse(_config["Jwt:RefreshTokenExpiryDays"]!))
            });
            await _db.SaveChangesAsync();
            var response = new AuthResponseDto(
            accessToken, refreshToken,
            DateTime.UtcNow.AddMinutes(double.Parse(_config["Jwt:AccessTokenExpiryMinutes"]!)),
            user.Username, roleName);
            return Ok(ApiResponse<AuthResponseDto>.Ok(response, "Login berhasil"));
        }
    }
}
