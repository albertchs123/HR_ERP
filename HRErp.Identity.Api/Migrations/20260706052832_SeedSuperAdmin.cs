using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRErp.Identity.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedSuperAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "EmployeeId", "IsActive", "PasswordHash", "RoleId", "UpdatedAt", "Username" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "superadmin@hrerp.local", null, true, "$2b$11$C1rDeLIfD8f2bZ92EVwgKOiBlkRoM8lZFb3OiR1fh8QL3tXrFEPu6", 1, null, "superadmin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
