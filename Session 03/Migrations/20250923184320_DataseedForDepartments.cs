using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Session_03.Migrations
{
    /// <inheritdoc />
    public partial class DataseedForDepartments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseStudent_Courses_CrsId",
                table: "CourseStudent");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseStudent_Students_StdId",
                table: "CourseStudent");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseStudent",
                table: "CourseStudent");

            migrationBuilder.DropIndex(
                name: "IX_CourseStudent_CrsId",
                table: "CourseStudent");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseStudent",
                table: "CourseStudent",
                columns: new[] { "CrsId", "StdId" });

            migrationBuilder.InsertData(
                schema: "Sales",
                table: "Departments",
                columns: new[] { "DeptId", "DateOfCreation", "DeptManagerId", "DepartmentName" },
                values: new object[,]
                {
                    { 40, new DateOnly(2024, 11, 1), null, "Design" },
                    { 50, new DateOnly(2024, 2, 10), null, "Software" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseStudent_StdId",
                table: "CourseStudent",
                column: "StdId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseStudent_Courses_CrsId",
                table: "CourseStudent",
                column: "CrsId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseStudent_Students_StdId",
                table: "CourseStudent",
                column: "StdId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseStudent_Courses_CrsId",
                table: "CourseStudent");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseStudent_Students_StdId",
                table: "CourseStudent");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseStudent",
                table: "CourseStudent");

            migrationBuilder.DropIndex(
                name: "IX_CourseStudent_StdId",
                table: "CourseStudent");

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "Departments",
                keyColumn: "DeptId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                schema: "Sales",
                table: "Departments",
                keyColumn: "DeptId",
                keyValue: 50);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseStudent",
                table: "CourseStudent",
                columns: new[] { "StdId", "CrsId" });

            migrationBuilder.CreateIndex(
                name: "IX_CourseStudent_CrsId",
                table: "CourseStudent",
                column: "CrsId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseStudent_Courses_CrsId",
                table: "CourseStudent",
                column: "CrsId",
                principalTable: "Courses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseStudent_Students_StdId",
                table: "CourseStudent",
                column: "StdId",
                principalTable: "Students",
                principalColumn: "Id");
        }
    }
}
