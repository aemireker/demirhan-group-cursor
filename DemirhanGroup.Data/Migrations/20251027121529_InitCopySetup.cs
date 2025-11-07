using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemirhanGroup.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitCopySetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 15, 28, 238, DateTimeKind.Utc).AddTicks(7042));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 15, 28, 238, DateTimeKind.Utc).AddTicks(7047));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 15, 28, 238, DateTimeKind.Utc).AddTicks(7051));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 15, 28, 238, DateTimeKind.Utc).AddTicks(7055));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 15, 28, 238, DateTimeKind.Utc).AddTicks(7199));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 15, 28, 238, DateTimeKind.Utc).AddTicks(7205));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 15, 28, 238, DateTimeKind.Utc).AddTicks(7210));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 10, 27, 12, 15, 28, 238, DateTimeKind.Utc).AddTicks(5630), "$2a$11$MAAJ5tXldTqmAixZdeAFoOdFjr.xVUFii8SaQFdRXIljfaJFiFdgi" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 4, 2, 593, DateTimeKind.Utc).AddTicks(8614));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 4, 2, 593, DateTimeKind.Utc).AddTicks(8619));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 4, 2, 593, DateTimeKind.Utc).AddTicks(8628));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 4, 2, 593, DateTimeKind.Utc).AddTicks(8632));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 4, 2, 593, DateTimeKind.Utc).AddTicks(8815));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 4, 2, 593, DateTimeKind.Utc).AddTicks(8824));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 10, 27, 12, 4, 2, 593, DateTimeKind.Utc).AddTicks(8831));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 10, 27, 12, 4, 2, 593, DateTimeKind.Utc).AddTicks(7060), "$2a$11$3X9cW19tDo0oomPSEM5om.ocPZ7mY4p./aXsf69w0NXpStM1hlsFi" });
        }
    }
}
