using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TurRez.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRezervasyon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rezervasyonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GirisTarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    CikisTarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    KisiSayisi = table.Column<int>(type: "int", nullable: false),
                    OdaTipiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervasyonlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rezervasyonlar_OdaTipleri_OdaTipiId",
                        column: x => x.OdaTipiId,
                        principalTable: "OdaTipleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Rezervasyonlar_OdaTipiId",
                table: "Rezervasyonlar",
                column: "OdaTipiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rezervasyonlar");
        }
    }
}
