using HRErp.Identity.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace HRErp.Identity.Api.Data
{
    public class IdentityDbContext : DbContext
    {
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options) { }
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "SuperAdmin", CreatedAt = new DateTime(2026, 1, 1) },
            new Role { Id = 2, Name = "Admin", CreatedAt = new DateTime(2026, 1, 1) },
            new Role { Id = 3, Name = "Employee", CreatedAt = new DateTime(2026, 1, 1) }
            );
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "superadmin",
                Email = "superadmin@hrerp.local",
                // Password: Admin@123 (hash BCrypt di-generate sekali, jangan hardcode plain text)
                PasswordHash = "$2b$11$C1rDeLIfD8f2bZ92EVwgKOiBlkRoM8lZFb3OiR1fh8QL3tXrFEPu6",
                RoleId = 1,
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            });
        }
    }
}
