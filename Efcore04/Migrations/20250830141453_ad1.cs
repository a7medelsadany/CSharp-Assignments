using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Efcore02.Migrations
{
    /// <inheritdoc />
    public partial class ad1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Department_Instructor_Ins_Id",
                table: "Department");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Department_FKDepartmentDeptId",
                table: "Employees");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructor_Department_Dept_Id",
                table: "Instructor");

            migrationBuilder.DropForeignKey(
                name: "FK_Student_Department_Dep_Id",
                table: "Student");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Department",
                table: "Department");

            migrationBuilder.RenameTable(
                name: "Department",
                newName: "Departments");

            migrationBuilder.RenameIndex(
                name: "IX_Department_Ins_Id",
                table: "Departments",
                newName: "IX_Departments_Ins_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Department_DeptName",
                table: "Departments",
                newName: "IX_Departments_DeptName");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Departments",
                table: "Departments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Instructor_Ins_Id",
                table: "Departments",
                column: "Ins_Id",
                principalTable: "Instructor",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Departments_FKDepartmentDeptId",
                table: "Employees",
                column: "FKDepartmentDeptId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Instructor_Departments_Dept_Id",
                table: "Instructor",
                column: "Dept_Id",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Student_Departments_Dep_Id",
                table: "Student",
                column: "Dep_Id",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Instructor_Ins_Id",
                table: "Departments");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Departments_FKDepartmentDeptId",
                table: "Employees");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructor_Departments_Dept_Id",
                table: "Instructor");

            migrationBuilder.DropForeignKey(
                name: "FK_Student_Departments_Dep_Id",
                table: "Student");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Departments",
                table: "Departments");

            migrationBuilder.RenameTable(
                name: "Departments",
                newName: "Department");

            migrationBuilder.RenameIndex(
                name: "IX_Departments_Ins_Id",
                table: "Department",
                newName: "IX_Department_Ins_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Departments_DeptName",
                table: "Department",
                newName: "IX_Department_DeptName");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Department",
                table: "Department",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Department_Instructor_Ins_Id",
                table: "Department",
                column: "Ins_Id",
                principalTable: "Instructor",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Department_FKDepartmentDeptId",
                table: "Employees",
                column: "FKDepartmentDeptId",
                principalTable: "Department",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Instructor_Department_Dept_Id",
                table: "Instructor",
                column: "Dept_Id",
                principalTable: "Department",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Student_Department_Dep_Id",
                table: "Student",
                column: "Dep_Id",
                principalTable: "Department",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
