using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TurRez.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Oteller",
                columns: new[] { "Id", "Ad", "GecelikFiyat", "Sehir", "Yildiz" },
                values: new object[,]
                {
                    { 1, "Rixos", 25000m, "Antalya", 5 },
                    { 2, "Kremlin Palace", 20000m, "Antalya", 5 },
                    { 3, "Hillside", 15000m, "Muğla", 4 }
                });

            migrationBuilder.InsertData(
                table: "OdaTipleri",
                columns: new[] { "Id", "Ad", "Kapasite", "OtelId" },
                values: new object[,]
                {
                    { 1, "Standart Oda", 2, 1 },
                    { 2, "Deluxe Oda", 3, 1 },
                    { 3, "Aile Suiti", 5, 1 },
                    { 4, "Standart Oda", 2, 2 },
                    { 5, "Deluxe Oda", 3, 2 },
                    { 6, "Standart Oda", 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "SezonFiyatlari",
                columns: new[] { "Id", "Baslangic", "Bitis", "GecelikFiyat", "OdaTipiId" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 11, 1), new DateOnly(2027, 5, 31), 12000m, 1 },
                    { 2, new DateOnly(2027, 6, 1), new DateOnly(2027, 9, 30), 25000m, 1 },
                    { 3, new DateOnly(2026, 11, 1), new DateOnly(2027, 5, 31), 18000m, 2 },
                    { 4, new DateOnly(2027, 6, 1), new DateOnly(2027, 9, 30), 35000m, 2 },
                    { 5, new DateOnly(2026, 11, 1), new DateOnly(2027, 5, 31), 28000m, 3 },
                    { 6, new DateOnly(2027, 6, 1), new DateOnly(2027, 9, 30), 52000m, 3 },
                    { 7, new DateOnly(2026, 11, 1), new DateOnly(2027, 5, 31), 10000m, 4 },
                    { 8, new DateOnly(2027, 6, 1), new DateOnly(2027, 9, 30), 20000m, 4 },
                    { 9, new DateOnly(2026, 11, 1), new DateOnly(2027, 5, 31), 15000m, 5 },
                    { 10, new DateOnly(2027, 6, 1), new DateOnly(2027, 9, 30), 30000m, 5 },
                    { 11, new DateOnly(2026, 11, 1), new DateOnly(2027, 5, 31), 8000m, 6 },
                    { 12, new DateOnly(2027, 6, 1), new DateOnly(2027, 9, 30), 15000m, 6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "SezonFiyatlari",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OdaTipleri",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OdaTipleri",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OdaTipleri",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OdaTipleri",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OdaTipleri",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OdaTipleri",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Oteller",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Oteller",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Oteller",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
