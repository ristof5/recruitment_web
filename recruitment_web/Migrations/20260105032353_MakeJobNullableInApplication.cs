using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace recruitment_web.Migrations
{
    /// <inheritdoc />
    public partial class MakeJobNullableInApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                column: "CreatedDate",
                value: new DateTime(2026, 1, 5, 10, 23, 52, 891, DateTimeKind.Local).AddTicks(9486));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 30, 11, 49, 5, 74, DateTimeKind.Local).AddTicks(3543));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 30, 11, 49, 5, 74, DateTimeKind.Local).AddTicks(3546));

            migrationBuilder.UpdateData(
                table: "Jobs",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 30, 11, 49, 5, 74, DateTimeKind.Local).AddTicks(3549));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 30, 11, 49, 5, 74, DateTimeKind.Local).AddTicks(3409));
        }
    }
}
