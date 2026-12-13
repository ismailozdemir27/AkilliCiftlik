using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkilliCiftlik.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkOlusturma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ciftlikler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Il = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Ilce = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Adres = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true),
                    Telefon = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ciftlikler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AdSoyad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Telefon = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Eposta = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Il = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Turler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Kategori = table.Column<int>(type: "INTEGER", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Irklar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    TurId = table.Column<int>(type: "INTEGER", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Irklar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Irklar_Turler_TurId",
                        column: x => x.TurId,
                        principalTable: "Turler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Hayvanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KupeNo = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Cinsiyet = table.Column<int>(type: "INTEGER", nullable: false),
                    DogumTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false),
                    Notlar = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Agirlik = table.Column<decimal>(type: "TEXT", precision: 8, scale: 2, nullable: false),
                    IrkId = table.Column<int>(type: "INTEGER", nullable: false),
                    CiftlikId = table.Column<int>(type: "INTEGER", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hayvanlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hayvanlar_Ciftlikler_CiftlikId",
                        column: x => x.CiftlikId,
                        principalTable: "Ciftlikler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Hayvanlar_Irklar_IrkId",
                        column: x => x.IrkId,
                        principalTable: "Irklar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ilanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HayvanId = table.Column<int>(type: "INTEGER", nullable: false),
                    Baslik = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    IlanTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false),
                    Fiyat = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ilanlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ilanlar_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SaglikKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HayvanId = table.Column<int>(type: "INTEGER", nullable: false),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IslemTuru = table.Column<int>(type: "INTEGER", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Veteriner = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Maliyet = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    SonrakiKontrolTarihi = table.Column<DateTime>(type: "TEXT", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaglikKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaglikKayitlari_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SutKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HayvanId = table.Column<int>(type: "INTEGER", nullable: false),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MiktarLitre = table.Column<decimal>(type: "TEXT", precision: 6, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SutKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SutKayitlari_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Satislar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IlanId = table.Column<int>(type: "INTEGER", nullable: false),
                    MusteriId = table.Column<int>(type: "INTEGER", nullable: false),
                    SatisTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SatisFiyati = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false),
                    OdemeTuru = table.Column<int>(type: "INTEGER", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Satislar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Satislar_Ilanlar_IlanId",
                        column: x => x.IlanId,
                        principalTable: "Ilanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Satislar_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Ciftlikler",
                columns: new[] { "Id", "Ad", "Adres", "GuncellemeTarihi", "Il", "Ilce", "OlusturmaTarihi", "Telefon" },
                values: new object[,]
                {
                    { 1, "Yeşilvadi Çiftliği", null, null, "Gaziantep", "Şahinbey", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "0342 000 00 00" },
                    { 2, "Toros Besi Çiftliği", null, null, "Kahramanmaraş", "Onikişubat", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "0344 000 00 00" }
                });

            migrationBuilder.InsertData(
                table: "Musteriler",
                columns: new[] { "Id", "AdSoyad", "Eposta", "GuncellemeTarihi", "Il", "OlusturmaTarihi", "Telefon" },
                values: new object[,]
                {
                    { 1, "Ahmet Yılmaz", null, null, "Gaziantep", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "0532 000 00 01" },
                    { 2, "Fatma Şahin", null, null, "Adana", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "0533 000 00 02" }
                });

            migrationBuilder.InsertData(
                table: "Turler",
                columns: new[] { "Id", "Ad", "GuncellemeTarihi", "Kategori", "OlusturmaTarihi" },
                values: new object[,]
                {
                    { 1, "Sığır", null, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Manda", null, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Koyun", null, 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Keçi", null, 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Tavuk", null, 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Irklar",
                columns: new[] { "Id", "Ad", "GuncellemeTarihi", "OlusturmaTarihi", "TurId" },
                values: new object[,]
                {
                    { 1, "Holstein", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, "Simental", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 3, "Montofon", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 4, "Yerli Kara", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 5, "Anadolu Mandası", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 6, "Merinos", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 7, "Akkaraman", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 8, "İvesi", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 9, "Saanen", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 10, "Kıl Keçisi", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 11, "Leghorn", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 }
                });

            migrationBuilder.InsertData(
                table: "Hayvanlar",
                columns: new[] { "Id", "Ad", "Agirlik", "CiftlikId", "Cinsiyet", "DogumTarihi", "Durum", "GuncellemeTarihi", "IrkId", "KupeNo", "Notlar", "OlusturmaTarihi" },
                values: new object[,]
                {
                    { 1, "Sarıkız", 620m, 1, 1, new DateTime(2022, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 1, "TR270000000001", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Benekli", 645m, 1, 1, new DateTime(2021, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 1, "TR270000000002", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Karabaş", 540m, 1, 2, new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 2, "TR270000000003", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Pamuk", 62m, 2, 1, new DateTime(2023, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 6, "TR460000000004", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Boncuk", 55m, 2, 1, new DateTime(2023, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 9, "TR460000000005", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "Tosun", 480m, 2, 2, new DateTime(2024, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 3, "TR460000000006", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Ilanlar",
                columns: new[] { "Id", "Aciklama", "Baslik", "Durum", "Fiyat", "GuncellemeTarihi", "HayvanId", "IlanTarihi", "OlusturmaTarihi" },
                values: new object[] { 1, "Sağlıklı, aşıları tam, besiye uygun.", "Satılık Simental Dana - 540 kg", 1, 165000m, null, 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "SaglikKayitlari",
                columns: new[] { "Id", "Aciklama", "GuncellemeTarihi", "HayvanId", "IslemTuru", "Maliyet", "OlusturmaTarihi", "SonrakiKontrolTarihi", "Tarih", "Veteriner" },
                values: new object[,]
                {
                    { 1, "Şap aşısı", null, 1, 1, 150m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Ayşe Kaya" },
                    { 2, "Mastitis tedavisi, 5 gün antibiyotik", null, 2, 2, 900m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Ayşe Kaya" },
                    { 3, "Çiçek aşısı", null, 4, 1, 40m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Mehmet Demir" }
                });

            migrationBuilder.InsertData(
                table: "SutKayitlari",
                columns: new[] { "Id", "GuncellemeTarihi", "HayvanId", "MiktarLitre", "OlusturmaTarihi", "Tarih" },
                values: new object[,]
                {
                    { 1, null, 1, 26m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, null, 2, 30m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, null, 1, 27m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, null, 2, 29m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, null, 1, 28m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, null, 2, 28m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, null, 1, 29m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, null, 2, 27m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, null, 1, 26m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, null, 2, 26m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, null, 1, 27m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, null, 2, 25m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, null, 1, 28m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, null, 2, 24m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, null, 1, 29m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, null, 2, 23m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, null, 1, 26m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, null, 2, 22m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, null, 1, 27m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, null, 2, 23m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, null, 1, 28m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 22, null, 2, 22m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, null, 1, 29m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, null, 2, 23m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 25, null, 1, 26m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 26, null, 2, 22m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 27, null, 1, 27m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 28, null, 2, 23m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hayvanlar_CiftlikId",
                table: "Hayvanlar",
                column: "CiftlikId");

            migrationBuilder.CreateIndex(
                name: "IX_Hayvanlar_IrkId",
                table: "Hayvanlar",
                column: "IrkId");

            migrationBuilder.CreateIndex(
                name: "IX_Hayvanlar_KupeNo",
                table: "Hayvanlar",
                column: "KupeNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ilanlar_HayvanId",
                table: "Ilanlar",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_Irklar_TurId",
                table: "Irklar",
                column: "TurId");

            migrationBuilder.CreateIndex(
                name: "IX_SaglikKayitlari_HayvanId",
                table: "SaglikKayitlari",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_Satislar_IlanId",
                table: "Satislar",
                column: "IlanId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Satislar_MusteriId",
                table: "Satislar",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_SutKayitlari_HayvanId_Tarih",
                table: "SutKayitlari",
                columns: new[] { "HayvanId", "Tarih" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Turler_Ad",
                table: "Turler",
                column: "Ad",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaglikKayitlari");

            migrationBuilder.DropTable(
                name: "Satislar");

            migrationBuilder.DropTable(
                name: "SutKayitlari");

            migrationBuilder.DropTable(
                name: "Ilanlar");

            migrationBuilder.DropTable(
                name: "Musteriler");

            migrationBuilder.DropTable(
                name: "Hayvanlar");

            migrationBuilder.DropTable(
                name: "Ciftlikler");

            migrationBuilder.DropTable(
                name: "Irklar");

            migrationBuilder.DropTable(
                name: "Turler");
        }
    }
}
