using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace recruitment_web.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserPasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 8, 11, 22, 12, 784, DateTimeKind.Local).AddTicks(8531));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 8, 11, 22, 12, 784, DateTimeKind.Local).AddTicks(8535));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 8, 11, 22, 12, 784, DateTimeKind.Local).AddTicks(8537));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "PasswordHash" },
                values: new object[] { new DateTime(2026, 1, 8, 11, 22, 12, 784, DateTimeKind.Local).AddTicks(8140), "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 5, 10, 23, 52, 891, DateTimeKind.Local).AddTicks(9614));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 5, 10, 23, 52, 891, DateTimeKind.Local).AddTicks(9617));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 5, 10, 23, 52, 891, DateTimeKind.Local).AddTicks(9620));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "PasswordHash" },
                values: new object[] { new DateTime(2026, 1, 5, 10, 23, 52, 891, DateTimeKind.Local).AddTicks(9486), "AQAAAAIAAYagAAAAEJ6eYNjKqVXRvDV+D8xK5Q==" });
        }
    }
}
