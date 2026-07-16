using HRErp.Employee.Api.Models;
using Microsoft.EntityFrameworkCore;
using Employees = HRErp.Employee.Api.Models.Employee;

namespace HRErp.Employee.Api.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options) { }
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Position> Positions => Set<Position>();
        public DbSet<Shift> Shifts => Set<Shift>();
        public DbSet<Employees> Employees => Set<Employees>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employees>().HasIndex(e => e.EmployeeCode).IsUnique();
            modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Code = "HR", Name = "Human Resources", CreatedAt = new DateTime(2026, 1, 1) },
            new Department
            {
                Id = 2,
                Code = "IT",
                Name = "Information Technology",
                CreatedAt = new DateTime(2026,1, 1)
            },
            new Department { Id = 3, Code = "FIN", Name = "Finance", CreatedAt = new DateTime(2026, 1, 1) }
            );
            modelBuilder.Entity<Position>().HasData(
            new Position { Id = 1, Name = "Staff", Level = 1, CreatedAt = new DateTime(2026, 1, 1) },
            new Position { Id = 2, Name = "Supervisor", Level = 2, CreatedAt = new DateTime(2026, 1, 1) },
            new Position { Id = 3, Name = "Manager", Level = 3, CreatedAt = new DateTime(2026, 1, 1) }
            );
            modelBuilder.Entity<Shift>().HasData(
            new Shift
            {
                Id = 1,
                Name = "Shift Pagi",
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(17,0, 0),
                CreatedAt = new DateTime(2026, 1, 1)
            }
            );
        }
    }
}
