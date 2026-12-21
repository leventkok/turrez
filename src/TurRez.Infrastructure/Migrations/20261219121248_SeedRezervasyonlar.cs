using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TurRez.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedRezervasyonlar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Rezervasyonlar",
                columns: new[] { "Id", "CikisTarihi", "GirisTarihi", "KisiSayisi", "OdaTipiId" },
                values: new object[,]
                {
                    { 1, new DateOnly(2027, 7, 15), new DateOnly(2027, 7, 10), 2, 1 },
                    { 2, new DateOnly(2027, 7, 5), new DateOnly(2027, 7, 1), 3, 5 },
                    { 3, new DateOnly(2027, 7, 20), new DateOnly(2027, 7, 15), 2, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Rezervasyonlar",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rezervasyonlar",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rezervasyonlar",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
