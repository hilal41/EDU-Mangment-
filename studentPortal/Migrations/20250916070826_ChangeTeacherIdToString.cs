using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace studentPortal.Migrations
{
    /// <inheritdoc />
    public partial class ChangeTeacherIdToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSalaries_Teachers_TeacherId",
                table: "TeacherSalaries");

            migrationBuilder.DropIndex(
                name: "IX_TeacherSalaries_TeacherId",
                table: "TeacherSalaries");

            migrationBuilder.AlterColumn<string>(
                name: "TeacherId",
                table: "TeacherSalaries",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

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

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSalary_TeacherId_SalaryMonth_Unique",
                table: "TeacherSalaries",
                columns: new[] { "TeacherId", "SalaryMonth" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSalaries_Teachers_TeacherId",
                table: "TeacherSalaries",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "TeacherId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSalaries_Teachers_TeacherId",
                table: "TeacherSalaries");

            migrationBuilder.DropIndex(
                name: "IX_TeacherSalary_TeacherId_SalaryMonth_Unique",
                table: "TeacherSalaries");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Teachers_TeacherId",
                table: "Teachers");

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

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSalaries_TeacherId",
                table: "TeacherSalaries",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSalaries_Teachers_TeacherId",
                table: "TeacherSalaries",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
