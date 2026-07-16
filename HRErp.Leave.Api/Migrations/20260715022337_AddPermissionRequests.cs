using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRErp.Leave.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPermissionRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PermissionDate",
                table: "PermissionRequests",
                newName: "StartDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "PermissionRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "TotalDays",
                table: "PermissionRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "PermissionRequests");

            migrationBuilder.DropColumn(
                name: "TotalDays",
                table: "PermissionRequests");

            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "PermissionRequests",
                newName: "PermissionDate");
        }
    }
}
