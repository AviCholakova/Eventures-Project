using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventuresApp.Migrations
{
    /// <inheritdoc />
    public partial class createDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "AdminId",
                column: "ONCreate",
                value: new DateTime(2026, 1, 18, 7, 45, 57, 212, DateTimeKind.Utc).AddTicks(8701));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ClientId",
                column: "ONCreate",
                value: new DateTime(2026, 1, 18, 7, 45, 57, 212, DateTimeKind.Utc).AddTicks(8789));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
