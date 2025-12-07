using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KambarioTipas",
                columns: table => new
                {
                    TipasID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pavadinimas = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Aprasymas = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MaxVietu = table.Column<int>(type: "int", nullable: false),
                    Kaina = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KambarioTipas", x => x.TipasID);
                });

            migrationBuilder.CreateTable(
                name: "Naudotojas",
                columns: table => new
                {
                    NaudotojasID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Vardas = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Pavarde = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GimimoData = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ElPastas = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Slaptazodis = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NaudotojoTipas = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Naudotojas", x => x.NaudotojasID);
                    table.CheckConstraint("CK_Naudotojas_NaudotojoTipas", "NaudotojoTipas IN ('Administratorius','Klientas','Darbuotojas')");
                });

            migrationBuilder.CreateTable(
                name: "Kambarys",
                columns: table => new
                {
                    KambarysID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pavadinimas = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Aprasymas = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    KainaParai = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    VietuSkaicius = table.Column<int>(type: "int", nullable: false),
                    Aukstas = table.Column<int>(type: "int", nullable: false),
                    YraBalkonas = table.Column<bool>(type: "bit", nullable: false),
                    Busena = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TipasID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kambarys", x => x.KambarysID);
                    table.CheckConstraint("CK_Kambarys_Busena", "Busena IN ('Laisvas','Uzimtas')");
                    table.ForeignKey(
                        name: "FK_Kambarys_KambarioTipas_TipasID",
                        column: x => x.TipasID,
                        principalTable: "KambarioTipas",
                        principalColumn: "TipasID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Nuotrauka",
                columns: table => new
                {
                    NuotraukaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KambarysID = table.Column<int>(type: "int", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Pavadinimas = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nuotrauka", x => x.NuotraukaID);
                    table.ForeignKey(
                        name: "FK_Nuotrauka_Kambarys_KambarysID",
                        column: x => x.KambarysID,
                        principalTable: "Kambarys",
                        principalColumn: "KambarysID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rezervacija",
                columns: table => new
                {
                    RezervacijaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NaudotojasID = table.Column<int>(type: "int", nullable: false),
                    KambarysID = table.Column<int>(type: "int", nullable: false),
                    RezervacijosData = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PapildomiPageidavimai = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervacija", x => x.RezervacijaID);
                    table.ForeignKey(
                        name: "FK_Rezervacija_Kambarys_KambarysID",
                        column: x => x.KambarysID,
                        principalTable: "Kambarys",
                        principalColumn: "KambarysID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rezervacija_Naudotojas_NaudotojasID",
                        column: x => x.NaudotojasID,
                        principalTable: "Naudotojas",
                        principalColumn: "NaudotojasID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AplankymoLaikotarpis",
                columns: table => new
                {
                    LaikotarpisID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RezervacijaID = table.Column<int>(type: "int", nullable: false),
                    AtvykimoData = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsvykimoData = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AplankymoLaikotarpis", x => x.LaikotarpisID);
                    table.ForeignKey(
                        name: "FK_AplankymoLaikotarpis_Rezervacija_RezervacijaID",
                        column: x => x.RezervacijaID,
                        principalTable: "Rezervacija",
                        principalColumn: "RezervacijaID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Apmokejimas",
                columns: table => new
                {
                    ApmokejimasID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NaudotojasID = table.Column<int>(type: "int", nullable: false),
                    RezervacijaID = table.Column<int>(type: "int", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Suma = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ApmokejimoBusena = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StripeID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Apmokejimas", x => x.ApmokejimasID);
                    table.CheckConstraint("CK_Apmokejimas_ApmokejimoBusena", "ApmokejimoBusena IN ('Apmoketas','Neapmoketas')");
                    table.ForeignKey(
                        name: "FK_Apmokejimas_Naudotojas_NaudotojasID",
                        column: x => x.NaudotojasID,
                        principalTable: "Naudotojas",
                        principalColumn: "NaudotojasID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Apmokejimas_Rezervacija_RezervacijaID",
                        column: x => x.RezervacijaID,
                        principalTable: "Rezervacija",
                        principalColumn: "RezervacijaID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Atsiliepimas",
                columns: table => new
                {
                    AtsiliepimasID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NaudotojasID = table.Column<int>(type: "int", nullable: false),
                    RezervacijaID = table.Column<int>(type: "int", nullable: false),
                    Komentaras = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Nuotrauka = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KambarysID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Atsiliepimas", x => x.AtsiliepimasID);
                    table.ForeignKey(
                        name: "FK_Atsiliepimas_Kambarys_KambarysID",
                        column: x => x.KambarysID,
                        principalTable: "Kambarys",
                        principalColumn: "KambarysID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Atsiliepimas_Naudotojas_NaudotojasID",
                        column: x => x.NaudotojasID,
                        principalTable: "Naudotojas",
                        principalColumn: "NaudotojasID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Atsiliepimas_Rezervacija_RezervacijaID",
                        column: x => x.RezervacijaID,
                        principalTable: "Rezervacija",
                        principalColumn: "RezervacijaID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Svecias",
                columns: table => new
                {
                    SveciasID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RezervacijaID = table.Column<int>(type: "int", nullable: false),
                    Vardas = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Pavarde = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GimimoData = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Svecias", x => x.SveciasID);
                    table.ForeignKey(
                        name: "FK_Svecias_Rezervacija_RezervacijaID",
                        column: x => x.RezervacijaID,
                        principalTable: "Rezervacija",
                        principalColumn: "RezervacijaID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ivertinimas",
                columns: table => new
                {
                    IvertinimasID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AtsiliepimasID = table.Column<int>(type: "int", nullable: false),
                    Balas = table.Column<int>(type: "int", nullable: false),
                    Kriterijus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ivertinimas", x => x.IvertinimasID);
                    table.CheckConstraint("CK_Ivertinimas_Kriterijus", "Kriterijus IN ('Svara','Aptarnavimas','Patogumai')");
                    table.ForeignKey(
                        name: "FK_Ivertinimas_Atsiliepimas_AtsiliepimasID",
                        column: x => x.AtsiliepimasID,
                        principalTable: "Atsiliepimas",
                        principalColumn: "AtsiliepimasID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AplankymoLaikotarpis_RezervacijaID",
                table: "AplankymoLaikotarpis",
                column: "RezervacijaID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Apmokejimas_NaudotojasID",
                table: "Apmokejimas",
                column: "NaudotojasID");

            migrationBuilder.CreateIndex(
                name: "IX_Apmokejimas_RezervacijaID",
                table: "Apmokejimas",
                column: "RezervacijaID");

            migrationBuilder.CreateIndex(
                name: "IX_Atsiliepimas_KambarysID",
                table: "Atsiliepimas",
                column: "KambarysID");

            migrationBuilder.CreateIndex(
                name: "IX_Atsiliepimas_NaudotojasID",
                table: "Atsiliepimas",
                column: "NaudotojasID");

            migrationBuilder.CreateIndex(
                name: "IX_Atsiliepimas_RezervacijaID",
                table: "Atsiliepimas",
                column: "RezervacijaID");

            migrationBuilder.CreateIndex(
                name: "IX_Ivertinimas_AtsiliepimasID",
                table: "Ivertinimas",
                column: "AtsiliepimasID");

            migrationBuilder.CreateIndex(
                name: "IX_Kambarys_TipasID",
                table: "Kambarys",
                column: "TipasID");

            migrationBuilder.CreateIndex(
                name: "IX_Nuotrauka_KambarysID",
                table: "Nuotrauka",
                column: "KambarysID");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacija_KambarysID",
                table: "Rezervacija",
                column: "KambarysID");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacija_NaudotojasID",
                table: "Rezervacija",
                column: "NaudotojasID");

            migrationBuilder.CreateIndex(
                name: "IX_Svecias_RezervacijaID",
                table: "Svecias",
                column: "RezervacijaID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AplankymoLaikotarpis");

            migrationBuilder.DropTable(
                name: "Apmokejimas");

            migrationBuilder.DropTable(
                name: "Ivertinimas");

            migrationBuilder.DropTable(
                name: "Nuotrauka");

            migrationBuilder.DropTable(
                name: "Svecias");

            migrationBuilder.DropTable(
                name: "Atsiliepimas");

            migrationBuilder.DropTable(
                name: "Rezervacija");

            migrationBuilder.DropTable(
                name: "Kambarys");

            migrationBuilder.DropTable(
                name: "Naudotojas");

            migrationBuilder.DropTable(
                name: "KambarioTipas");
        }
    }
}
