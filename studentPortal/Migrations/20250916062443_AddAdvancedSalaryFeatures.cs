using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace studentPortal.Migrations
{
    /// <inheritdoc />
    public partial class AddAdvancedSalaryFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "TeacherSalaries",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "TeacherSalaries",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "TeacherSalaries",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "TeacherSalaries",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "TeacherSalaries");

            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "TeacherSalaries");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TeacherSalaries");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "TeacherSalaries");
        }
    }
}
