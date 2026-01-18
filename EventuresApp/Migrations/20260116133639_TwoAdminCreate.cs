using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventuresApp.Migrations
{
    /// <inheritdoc />
    public partial class TwoAdminCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "AdminId",
                column: "ONCreate",
                value: new DateTime(2026, 1, 16, 13, 36, 39, 182, DateTimeKind.Utc).AddTicks(9528));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ClientId",
                column: "ONCreate",
                value: new DateTime(2026, 1, 16, 13, 36, 39, 182, DateTimeKind.Utc).AddTicks(9605));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "AdminId",
                column: "ONCreate",
                value: new DateTime(2026, 1, 16, 13, 2, 27, 206, DateTimeKind.Utc).AddTicks(5825));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ClientId",
                column: "ONCreate",
                value: new DateTime(2026, 1, 16, 13, 2, 27, 206, DateTimeKind.Utc).AddTicks(5884));
        }
    }
}
