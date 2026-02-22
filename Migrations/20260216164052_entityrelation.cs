using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace studentApi.Migrations
{
    /// <inheritdoc />
    public partial class entityrelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Chair_Students_StudentId",
                table: "Chair");

            migrationBuilder.DropIndex(
                name: "IX_Chair_StudentId",
                table: "Chair");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Chair");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Students",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "Major",
                table: "Students",
                newName: "Name");

            migrationBuilder.AlterColumn<int>(
                name: "Age",
                table: "Students",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ChairId",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Chair",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 89, "12Legs" },
                    { 3000, "10legs" }
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "ID", "Name" },
                values: new object[,]
                {
                    { 1, "DataStructure" },
                    { 1000, "DataAnalysis" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_ChairId",
                table: "Students",
                column: "ChairId",
                unique: true,
                filter: "[ChairId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Chair_ChairId",
                table: "Students",
                column: "ChairId",
                principalTable: "Chair",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Chair_ChairId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_ChairId",
                table: "Students");

            migrationBuilder.DeleteData(
                table: "Chair",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Chair",
                keyColumn: "Id",
                keyValue: 3000);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "ID",
                keyValue: 1000);

            migrationBuilder.DropColumn(
                name: "ChairId",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Students",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Students",
                newName: "Major");

            migrationBuilder.AlterColumn<int>(
                name: "Age",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "StudentId",
                table: "Chair",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Chair_StudentId",
                table: "Chair",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Chair_Students_StudentId",
                table: "Chair",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
