using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace studentPortal.Migrations
{
    /// <inheritdoc />
    public partial class DropTeacherSalaryTableFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TeacherSalaries");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
