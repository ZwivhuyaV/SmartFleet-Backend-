using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartFleet.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedClaims : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Claims",
                columns: new[] { "Id", "DateReported", "Description", "EstimatedCost", "Status", "VehicleReg" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rear-end collision damage", 18500m, 0, "GP 12 AB CD" },
                    { 2, new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Windscreen replacement", 4200m, 1, "GP 34 EF GH" },
                    { 3, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hail damage — full panel respray", 32000m, 0, "WC 56 IJ KL" },
                    { 4, new DateTime(2026, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Theft of catalytic converter", 15800m, 2, "GP 78 MN OP" },
                    { 5, new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Side mirror — parking incident", 3100m, 1, "GP 90 QR ST" },
                    { 6, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Engine fire damage", 54000m, 0, "NW 11 UV WX" },
                    { 7, new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pothole — suspension damage", 8750m, 1, "GP 22 YZ AB" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
