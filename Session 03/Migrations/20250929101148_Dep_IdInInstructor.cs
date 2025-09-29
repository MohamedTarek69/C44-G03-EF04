using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Session_03.Migrations
{
    /// <inheritdoc />
    public partial class Dep_IdInInstructor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Instructors_Departments_InstructorDepartmentDept_Id",
                table: "Instructors");

            migrationBuilder.DropIndex(
                name: "IX_Instructors_InstructorDepartmentDept_Id",
                table: "Instructors");

            migrationBuilder.DropColumn(
                name: "InstructorDepartmentDept_Id",
                table: "Instructors");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_Dept_ID",
                table: "Instructors",
                column: "Dept_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Instructors_Departments_Dept_ID",
                table: "Instructors",
                column: "Dept_ID",
                principalTable: "Departments",
                principalColumn: "Dept_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Instructors_Departments_Dept_ID",
                table: "Instructors");

            migrationBuilder.DropIndex(
                name: "IX_Instructors_Dept_ID",
                table: "Instructors");

            migrationBuilder.AddColumn<int>(
                name: "InstructorDepartmentDept_Id",
                table: "Instructors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_InstructorDepartmentDept_Id",
                table: "Instructors",
                column: "InstructorDepartmentDept_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Instructors_Departments_InstructorDepartmentDept_Id",
                table: "Instructors",
                column: "InstructorDepartmentDept_Id",
                principalTable: "Departments",
                principalColumn: "Dept_Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
