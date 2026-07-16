using HRErp.Leave.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HRErp.Leave.Api.Data
{
    public class LeaveDbContext : DbContext
    {
        public LeaveDbContext(DbContextOptions<LeaveDbContext> options) : base(options) { }
        public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
        public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
        public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
        public DbSet<PermissionRequest> PermissionRequests => Set<PermissionRequest>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LeaveType>().HasData(
            new LeaveType
            {
                Id = 1,
                Name = "Cuti Tahunan",
                DefaultQuotaPerYear = 12,
                CreatedAt = new DateTime(2026,
            1, 1)
            },
            new LeaveType
            {
                Id = 2,
                Name = "Cuti Sakit",
                DefaultQuotaPerYear = 12,
                CreatedAt = new DateTime(2026,
            1, 1)
            },
            new LeaveType
            {
                Id = 3,
                Name = "Cuti Melahirkan",
                DefaultQuotaPerYear = 90,
                CreatedAt = new DateTime(2026, 1, 1)
            }
            );
        }
    }
}
