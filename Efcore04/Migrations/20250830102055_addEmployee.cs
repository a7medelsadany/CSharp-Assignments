using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Efcore02.Migrations
{
    /// <inheritdoc />
    public partial class addEmployee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Department",
                newName: "DeptName");

            migrationBuilder.RenameIndex(
                name: "IX_Department_Name",
                table: "Department",
                newName: "IX_Department_DeptName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DeptName",
                table: "Department",
                newName: "Name");

            migrationBuilder.RenameIndex(
                name: "IX_Department_DeptName",
                table: "Department",
                newName: "IX_Department_Name");
        }
    }
}
