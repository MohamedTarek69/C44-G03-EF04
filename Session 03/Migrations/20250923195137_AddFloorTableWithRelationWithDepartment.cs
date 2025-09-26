using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Session_03.Migrations
{
    /// <inheritdoc />
    public partial class AddFloorTableWithRelationWithDepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FloorId",
                schema: "Sales",
                table: "Departments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Floors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Floors", x => x.Id);
                });

            migrationBuilder.UpdateData(
                schema: "Sales",
                table: "Departments",
                keyColumn: "DeptId",
                keyValue: 40,
                column: "FloorId",
                value: null);

            migrationBuilder.UpdateData(
                schema: "Sales",
                table: "Departments",
                keyColumn: "DeptId",
                keyValue: 50,
                column: "FloorId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_FloorId",
                schema: "Sales",
                table: "Departments",
                column: "FloorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Floors_FloorId",
                schema: "Sales",
                table: "Departments",
                column: "FloorId",
                principalTable: "Floors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Floors_FloorId",
                schema: "Sales",
                table: "Departments");

            migrationBuilder.DropTable(
                name: "Floors");

            migrationBuilder.DropIndex(
                name: "IX_Departments_FloorId",
                schema: "Sales",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "FloorId",
                schema: "Sales",
                table: "Departments");
        }
    }
}
