using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Carbon.API.Migrations
{
    /// <inheritdoc />
    public partial class seedDatacarbonFootprint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "carbonFootPrints",
                columns: new[] { "Id", "RecordedAt", "Source", "ValueKgCo2" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 22, 7, 23, 41, 516, DateTimeKind.Utc).AddTicks(7230), "Electricity", 120.5 },
                    { 2, new DateTime(2025, 11, 22, 7, 23, 41, 516, DateTimeKind.Utc).AddTicks(7230), "Travel", 300.0 },
                    { 3, new DateTime(2025, 11, 22, 7, 23, 41, 516, DateTimeKind.Utc).AddTicks(7240), "Food", 50.299999999999997 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "carbonFootPrints",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "carbonFootPrints",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "carbonFootPrints",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
