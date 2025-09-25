using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace studentPortal.Migrations
{
    /// <inheritdoc />
    public partial class ClearTeacherSalariesAndUpdateSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Clear existing TeacherSalaries data to avoid conversion issues
            migrationBuilder.Sql("DELETE FROM TeacherSalaries");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSalaries_Teachers_TeacherId",
                table: "TeacherSalaries");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Teachers_TeacherId",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "TeacherSalaries");

            migrationBuilder.AlterColumn<Guid>(
                name: "TeacherId",
                table: "TeacherSalaries",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "TeacherId",
                table: "Teachers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSalaries_Teachers_TeacherId",
                table: "TeacherSalaries",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSalaries_Teachers_TeacherId",
                table: "TeacherSalaries");

            migrationBuilder.AlterColumn<string>(
                name: "TeacherId",
                table: "TeacherSalaries",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "TeacherSalaries",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "TeacherId",
                table: "Teachers",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Teachers_TeacherId",
                table: "Teachers",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSalaries_Teachers_TeacherId",
                table: "TeacherSalaries",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "TeacherId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
