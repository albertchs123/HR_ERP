using HRErp.Attendance.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace HRErp.Attendance.Api.Data
{
    public class AttendanceDbContext : DbContext
    {
        public AttendanceDbContext(DbContextOptions<AttendanceDbContext> options) : base(options) { }
        public DbSet<Holiday> Holidays => Set<Holiday>();
        public DbSet<WorkSchedule> WorkSchedules => Set<WorkSchedule>();
        public DbSet<AttendanceLog> AttendanceLogs => Set<AttendanceLog>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Holiday>().HasData(
            new Holiday
            {
                Id = 1,
                Date = new DateTime(2026, 8, 17),
                Name = "Hari Kemerdekaan",
                CreatedAt = new DateTime(2026, 1, 1)
            }
            );
        }
    }
}