using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "Users",
                newName: "UserName");

            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 19, 53, 12, 620, DateTimeKind.Local).AddTicks(4766));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt", "UserName" },
                values: new object[] { new DateTime(2025, 8, 25, 18, 53, 12, 620, DateTimeKind.Utc).AddTicks(5534), new DateTime(2025, 8, 25, 18, 53, 12, 620, DateTimeKind.Utc).AddTicks(5535), "Aliuahmadannur" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "Users",
                newName: "LastName");

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "Users",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 19, 41, 31, 943, DateTimeKind.Local).AddTicks(1111));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "FirstName", "LastName", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 25, 18, 41, 31, 943, DateTimeKind.Utc).AddTicks(1520), "Aliu", "Ahmadannur", new DateTime(2025, 8, 25, 18, 41, 31, 943, DateTimeKind.Utc).AddTicks(1520) });
        }
    }
}
