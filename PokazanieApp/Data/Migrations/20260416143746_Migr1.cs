using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokazanieApp.Migrations
{
    /// <inheritdoc />
    public partial class Migr1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Abonents",
                columns: table => new
                {
                    KodAbonenta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Familiya = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Imya = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Otchestvo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Abonents", x => x.KodAbonenta);
                });

            migrationBuilder.CreateTable(
                name: "Schetchiks",
                columns: table => new
                {
                    KodSchetchika = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomerSchetchika = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipSchetchika = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataUstanovki = table.Column<DateOnly>(type: "date", nullable: false),
                    KodAbonenta = table.Column<int>(type: "int", nullable: false),
                    AbonentKodAbonenta = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schetchiks", x => x.KodSchetchika);
                    table.ForeignKey(
                        name: "FK_Schetchiks_Abonents_AbonentKodAbonenta",
                        column: x => x.AbonentKodAbonenta,
                        principalTable: "Abonents",
                        principalColumn: "KodAbonenta",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pokazanies",
                columns: table => new
                {
                    KodPokazaniya = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KodSchetchika = table.Column<int>(type: "int", nullable: false),
                    DataPokazaniya = table.Column<DateOnly>(type: "date", nullable: false),
                    ZnacheniePokazaniya = table.Column<int>(type: "int", nullable: false),
                    SchetchikKodSchetchika = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pokazanies", x => x.KodPokazaniya);
                    table.ForeignKey(
                        name: "FK_Pokazanies_Schetchiks_SchetchikKodSchetchika",
                        column: x => x.SchetchikKodSchetchika,
                        principalTable: "Schetchiks",
                        principalColumn: "KodSchetchika",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pokazanies_SchetchikKodSchetchika",
                table: "Pokazanies",
                column: "SchetchikKodSchetchika");

            migrationBuilder.CreateIndex(
                name: "IX_Schetchiks_AbonentKodAbonenta",
                table: "Schetchiks",
                column: "AbonentKodAbonenta");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pokazanies");

            migrationBuilder.DropTable(
                name: "Schetchiks");

            migrationBuilder.DropTable(
                name: "Abonents");
        }
    }
}
