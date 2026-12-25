using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkilliCiftlik.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class GiderTablosu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Giderler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CiftlikId = table.Column<int>(type: "INTEGER", nullable: false),
                    HayvanId = table.Column<int>(type: "INTEGER", nullable: true),
                    Tur = table.Column<int>(type: "INTEGER", nullable: false),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true),
                    Tutar = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Giderler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Giderler_Ciftlikler_CiftlikId",
                        column: x => x.CiftlikId,
                        principalTable: "Ciftlikler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Giderler_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Giderler",
                columns: new[] { "Id", "Aciklama", "CiftlikId", "GuncellemeTarihi", "HayvanId", "OlusturmaTarihi", "Tarih", "Tur", "Tutar" },
                values: new object[,]
                {
                    { 1, "Aylık kaba ve kesif yem", 1, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 13500m },
                    { 2, "Aylık besi yemi", 2, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 12000m },
                    { 3, "Aylık süt yemi", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 17500m },
                    { 4, "Sağım ve bakım işçiliği", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 16000m },
                    { 5, "Elektrik ve su", 1, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1450m },
                    { 6, "Elektrik ve su", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 2100m },
                    { 7, "Aylık kaba ve kesif yem", 1, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 13900m },
                    { 8, "Aylık besi yemi", 2, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 12400m },
                    { 9, "Aylık süt yemi", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 17900m },
                    { 10, "Sağım ve bakım işçiliği", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 16000m },
                    { 11, "Elektrik ve su", 1, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1550m },
                    { 12, "Elektrik ve su", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 2200m },
                    { 13, "Aylık kaba ve kesif yem", 1, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 14300m },
                    { 14, "Aylık besi yemi", 2, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 12800m },
                    { 15, "Aylık süt yemi", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 18300m },
                    { 16, "Sağım ve bakım işçiliği", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 16000m },
                    { 17, "Elektrik ve su", 1, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1650m },
                    { 18, "Elektrik ve su", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 2300m },
                    { 19, "Aylık kaba ve kesif yem", 1, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 14700m },
                    { 20, "Aylık besi yemi", 2, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 13200m },
                    { 21, "Aylık süt yemi", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 18700m },
                    { 22, "Sağım ve bakım işçiliği", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 16000m },
                    { 23, "Elektrik ve su", 1, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1750m },
                    { 24, "Elektrik ve su", 3, null, null, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 2400m },
                    { 25, "Alıcıya teslim nakliyesi", 2, null, 20, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 3500m },
                    { 26, "Besi dönemi ek yem", 2, null, 21, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 9800m },
                    { 27, "Alıcıya teslim nakliyesi", 2, null, 21, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 3200m },
                    { 28, "Tırnak bakımı", 1, null, 1, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 850m },
                    { 29, "Tırnak bakımı", 1, null, 2, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 850m },
                    { 30, "Tırnak bakımı", 3, null, 9, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 900m },
                    { 31, "Besi dönemi ek yem", 2, null, 13, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6400m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Giderler_CiftlikId",
                table: "Giderler",
                column: "CiftlikId");

            migrationBuilder.CreateIndex(
                name: "IX_Giderler_HayvanId",
                table: "Giderler",
                column: "HayvanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Giderler");
        }
    }
}
