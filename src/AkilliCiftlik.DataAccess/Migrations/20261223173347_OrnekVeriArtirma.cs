using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkilliCiftlik.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class OrnekVeriArtirma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Ciftlikler",
                columns: new[] { "Id", "Ad", "Adres", "GuncellemeTarihi", "Il", "Ilce", "OlusturmaTarihi", "Telefon" },
                values: new object[] { 3, "Harput Süt Çiftliği", null, null, "Elazığ", "Merkez", new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "0424 000 00 00" });

            migrationBuilder.InsertData(
                table: "Hayvanlar",
                columns: new[] { "Id", "Ad", "Agirlik", "CiftlikId", "Cinsiyet", "DogumTarihi", "Durum", "GuncellemeTarihi", "IrkId", "KupeNo", "Notlar", "OlusturmaTarihi" },
                values: new object[,]
                {
                    { 11, "Yıldız", 540m, 1, 1, new DateTime(2023, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 1, "TR270000000011", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, "Bahar", 665m, 1, 1, new DateTime(2021, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 2, "TR270000000012", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, "Aslan", 565m, 2, 2, new DateTime(2024, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 2, "TR460000000013", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, "Duman", 455m, 2, 2, new DateTime(2024, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 3, "TR460000000014", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, "Kara", 390m, 2, 2, new DateTime(2024, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 4, "TR460000000015", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, "Fındık", 340m, 1, 1, new DateTime(2022, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 4, "TR270000000016", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, "Poyraz", 410m, 2, 2, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 2, "TR460000000017", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, "Boran", 610m, 2, 2, new DateTime(2023, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, 2, "TR460000000020", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, "Çakır", 590m, 2, 2, new DateTime(2023, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, 3, "TR460000000021", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 25, "Kıvırcık", 64m, 2, 1, new DateTime(2023, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 6, "TR460000000025", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 26, "Bulut", 82m, 2, 2, new DateTime(2024, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 6, "TR460000000026", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 27, "Kar", 58m, 1, 1, new DateTime(2022, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 7, "TR270000000027", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 28, "Yaman", 76m, 1, 2, new DateTime(2024, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 7, "TR270000000028", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 29, "Lale", 55m, 1, 1, new DateTime(2023, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 8, "TR270000000029", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 30, "Menekşe", 52m, 1, 1, new DateTime(2023, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 8, "TR270000000030", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 31, "Koçero", 88m, 2, 2, new DateTime(2023, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, 7, "TR460000000031", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 32, "Zeytin", 44m, 2, 1, new DateTime(2024, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 6, "TR460000000032", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 35, "Çıtır", 46m, 2, 1, new DateTime(2023, 10, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 10, "TR460000000035", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 36, "Efe", 61m, 2, 2, new DateTime(2024, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 10, "TR460000000036", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 37, "Sakız", 72m, 1, 2, new DateTime(2023, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, 9, "TR270000000037", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 38, "Çilli", 1.8m, 1, 1, new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 11, "TR270000000038", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 39, "Sultan", 1.9m, 1, 1, new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 11, "TR270000000039", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 40, "Pullu", 1.7m, 1, 1, new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 11, "TR270000000040", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Musteriler",
                columns: new[] { "Id", "AdSoyad", "Eposta", "GuncellemeTarihi", "Il", "OlusturmaTarihi", "Telefon" },
                values: new object[,]
                {
                    { 3, "Mustafa Kılıç", null, null, "Elazığ", new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "0530 000 00 03" },
                    { 4, "Zeynep Arslan", null, null, "Malatya", new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "0530 000 00 04" },
                    { 5, "Hasan Çelik", null, null, "Diyarbakır", new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "0530 000 00 05" },
                    { 6, "Emine Koç", null, null, "Kahramanmaraş", new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "0530 000 00 06" },
                    { 7, "İbrahim Doğan", null, null, "Gaziantep", new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "0530 000 00 07" },
                    { 8, "Hatice Aydın", null, null, "Adana", new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "0530 000 00 08" }
                });

            migrationBuilder.InsertData(
                table: "SutKayitlari",
                columns: new[] { "Id", "GuncellemeTarihi", "HayvanId", "MiktarLitre", "OlusturmaTarihi", "Tarih" },
                values: new object[,]
                {
                    { 155, null, 1, 27.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 156, null, 2, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 166, null, 1, 28.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 167, null, 2, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 177, null, 1, 25.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 178, null, 2, 24.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 188, null, 1, 26.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 189, null, 2, 25.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 199, null, 1, 27.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 200, null, 2, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 210, null, 1, 27.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 211, null, 2, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 221, null, 1, 28.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 222, null, 2, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 232, null, 1, 25.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 233, null, 2, 24.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 243, null, 1, 26.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 244, null, 2, 25.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 254, null, 1, 27.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 255, null, 2, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 265, null, 1, 27.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 266, null, 2, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 276, null, 1, 28.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 277, null, 2, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 287, null, 1, 25.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 288, null, 2, 24.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 298, null, 1, 26.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 299, null, 2, 25.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 309, null, 1, 27.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 310, null, 2, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 320, null, 1, 27.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 321, null, 2, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 331, null, 1, 28.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 332, null, 2, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 342, null, 1, 25.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 343, null, 2, 24.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 353, null, 1, 26.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 354, null, 2, 25.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 364, null, 1, 27.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 365, null, 2, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 375, null, 1, 27.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 376, null, 2, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 386, null, 1, 28.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 387, null, 2, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Hayvanlar",
                columns: new[] { "Id", "Ad", "Agirlik", "CiftlikId", "Cinsiyet", "DogumTarihi", "Durum", "GuncellemeTarihi", "IrkId", "KupeNo", "Notlar", "OlusturmaTarihi" },
                values: new object[,]
                {
                    { 7, "Papatya", 610m, 3, 1, new DateTime(2021, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 1, "TR230000000007", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "Nazlı", 595m, 3, 1, new DateTime(2022, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 1, "TR230000000008", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "Gülizar", 680m, 3, 1, new DateTime(2020, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 2, "TR230000000009", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "Ceylan", 560m, 3, 1, new DateTime(2022, 5, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 3, "TR230000000010", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, "Şimşek", 285m, 3, 2, new DateTime(2025, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 1, "TR230000000018", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, "Pınar", 230m, 3, 1, new DateTime(2025, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 1, "TR230000000019", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 22, "Karagöz", 590m, 3, 1, new DateTime(2020, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 5, "TR230000000022", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, "Maviş", 565m, 3, 1, new DateTime(2021, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 5, "TR230000000023", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, "Paşa", 620m, 3, 2, new DateTime(2023, 9, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 5, "TR230000000024", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 33, "Elmas", 58m, 3, 1, new DateTime(2022, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 9, "TR230000000033", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 34, "İnci", 53m, 3, 1, new DateTime(2023, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 9, "TR230000000034", null, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Ilanlar",
                columns: new[] { "Id", "Aciklama", "Baslik", "Durum", "Fiyat", "GuncellemeTarihi", "HayvanId", "IlanTarihi", "OlusturmaTarihi" },
                values: new object[,]
                {
                    { 2, "Sağlıklı, aşıları tam.", "Satılık Simental Tosun - 610 kg", 2, 198000m, null, 20, new DateTime(2026, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Sağlıklı, aşıları tam.", "Satılık Akkaraman Koç - 88 kg", 2, 27500m, null, 31, new DateTime(2026, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Sağlıklı, aşıları tam.", "Satılık Montofon Tosun - 590 kg", 2, 189000m, null, 21, new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Sağlıklı, aşıları tam.", "Satılık Saanen Teke - 72 kg", 2, 21000m, null, 37, new DateTime(2026, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "Sağlıklı, aşıları tam.", "Satılık Simental Dana - 565 kg", 1, 186000m, null, 13, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "Sağlıklı, aşıları tam.", "Satılık Yerli Kara Tosun - 390 kg", 1, 118000m, null, 15, new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "Sağlıklı, aşıları tam.", "Satılık Merinos Koç - 82 kg", 1, 25500m, null, 26, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "SaglikKayitlari",
                columns: new[] { "Id", "Aciklama", "GuncellemeTarihi", "HayvanId", "IslemTuru", "Maliyet", "OlusturmaTarihi", "SonrakiKontrolTarihi", "Tarih", "Veteriner" },
                values: new object[,]
                {
                    { 8, "Brusella aşısı", null, 11, 1, 180m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Ayşe Kaya" },
                    { 9, "Mastitis tedavisi", null, 12, 2, 900m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Mehmet Demir" },
                    { 10, "Genel sağlık kontrolü", null, 14, 3, 300m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Ayşe Kaya" },
                    { 14, "Çiçek aşısı", null, 25, 1, 40m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Ayşe Kaya" },
                    { 15, "İç parazit ilaçlaması", null, 27, 2, 60m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Mehmet Demir" },
                    { 16, "Çiçek aşısı", null, 29, 1, 40m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Ayşe Kaya" },
                    { 18, "Solunum yolu enfeksiyonu tedavisi", null, 36, 2, 350m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Ayşe Kaya" }
                });

            migrationBuilder.InsertData(
                table: "SutKayitlari",
                columns: new[] { "Id", "GuncellemeTarihi", "HayvanId", "MiktarLitre", "OlusturmaTarihi", "Tarih" },
                values: new object[,]
                {
                    { 33, null, 12, 22.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 42, null, 12, 22.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 51, null, 12, 23.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 60, null, 12, 20.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 69, null, 12, 21.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 78, null, 12, 22.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 87, null, 12, 22.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 96, null, 12, 23.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 105, null, 12, 20.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 114, null, 12, 21.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 123, null, 12, 22.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 132, null, 12, 22.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 141, null, 12, 23.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 150, null, 12, 20.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 161, null, 12, 21.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 172, null, 12, 22.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 183, null, 12, 22.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 194, null, 12, 23.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 205, null, 12, 20.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 216, null, 12, 21.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 227, null, 12, 22.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 238, null, 12, 22.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 249, null, 12, 23.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 260, null, 12, 20.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 271, null, 12, 21.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 282, null, 12, 22.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 293, null, 12, 22.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 304, null, 12, 23.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 315, null, 12, 20.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 326, null, 12, 14.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 337, null, 12, 15.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 348, null, 12, 15.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 359, null, 12, 16.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 370, null, 12, 13.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 381, null, 12, 14.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 392, null, 12, 15.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "SaglikKayitlari",
                columns: new[] { "Id", "Aciklama", "GuncellemeTarihi", "HayvanId", "IslemTuru", "Maliyet", "OlusturmaTarihi", "SonrakiKontrolTarihi", "Tarih", "Veteriner" },
                values: new object[,]
                {
                    { 4, "Şap aşısı", null, 7, 1, 150m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Ayşe Kaya" },
                    { 5, "Şap aşısı", null, 8, 1, 150m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Mehmet Demir" },
                    { 6, "Gebelik muayenesi, 5 aylık gebe", null, 9, 3, 400m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Ayşe Kaya" },
                    { 7, "Ayak iltihabı tedavisi", null, 10, 2, 750m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Mehmet Demir" },
                    { 11, "Buzağı septisemi aşısı", null, 19, 1, 120m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Mehmet Demir" },
                    { 12, "Şap aşısı", null, 22, 1, 150m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Ayşe Kaya" },
                    { 13, "Boynuz kırığı operasyonu", null, 24, 4, 2400m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Mehmet Demir" },
                    { 17, "Gebelik muayenesi", null, 33, 3, 250m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vet. Hek. Mehmet Demir" }
                });

            migrationBuilder.InsertData(
                table: "Satislar",
                columns: new[] { "Id", "GuncellemeTarihi", "IlanId", "MusteriId", "OdemeTuru", "OlusturmaTarihi", "SatisFiyati", "SatisTarihi" },
                values: new object[,]
                {
                    { 1, null, 2, 1, 2, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 195000m, new DateTime(2026, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, null, 3, 6, 1, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 27000m, new DateTime(2026, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, null, 4, 3, 4, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 185000m, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, null, 5, 4, 1, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 20500m, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "SutKayitlari",
                columns: new[] { "Id", "GuncellemeTarihi", "HayvanId", "MiktarLitre", "OlusturmaTarihi", "Tarih" },
                values: new object[,]
                {
                    { 29, null, 7, 25.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 30, null, 8, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 31, null, 9, 21.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 32, null, 10, 18.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 34, null, 22, 9.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 35, null, 23, 7.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 36, null, 33, 2.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 37, null, 34, 2.7m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 38, null, 7, 25.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 39, null, 8, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 40, null, 9, 22.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 41, null, 10, 19.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 43, null, 22, 9.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 44, null, 23, 7.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 45, null, 33, 2.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 46, null, 34, 2.9m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 47, null, 7, 26.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 48, null, 8, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 49, null, 9, 19.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 50, null, 10, 19.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 52, null, 22, 9.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 53, null, 23, 8.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 54, null, 33, 3.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 55, null, 34, 2.1m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 56, null, 7, 23.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 57, null, 8, 24.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 58, null, 9, 20.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 59, null, 10, 20.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 61, null, 22, 8.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 62, null, 23, 8.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 63, null, 33, 3.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 64, null, 34, 2.3m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 65, null, 7, 24.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 66, null, 8, 25.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 67, null, 9, 21.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 68, null, 10, 17.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 70, null, 22, 8.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 71, null, 23, 8.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 72, null, 33, 3.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 73, null, 34, 2.5m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 74, null, 7, 25.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 75, null, 8, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 76, null, 9, 21.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 77, null, 10, 18.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 79, null, 22, 9.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 80, null, 23, 7.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 81, null, 33, 2.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 82, null, 34, 2.7m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 83, null, 7, 25.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 84, null, 8, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 85, null, 9, 22.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 86, null, 10, 19.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 88, null, 22, 9.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 89, null, 23, 7.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 90, null, 33, 2.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 91, null, 34, 2.9m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 92, null, 7, 26.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 93, null, 8, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 94, null, 9, 19.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 95, null, 10, 19.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 97, null, 22, 9.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 98, null, 23, 8.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 99, null, 33, 3.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 100, null, 34, 2.1m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 101, null, 7, 23.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 102, null, 8, 24.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 103, null, 9, 20.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 104, null, 10, 20.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 106, null, 22, 8.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 107, null, 23, 8.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 108, null, 33, 3.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 109, null, 34, 2.3m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 110, null, 7, 24.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 111, null, 8, 25.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 112, null, 9, 21.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 113, null, 10, 17.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 115, null, 22, 8.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 116, null, 23, 8.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 117, null, 33, 3.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 118, null, 34, 2.5m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 119, null, 7, 25.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 120, null, 8, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 121, null, 9, 21.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 122, null, 10, 18.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 124, null, 22, 9.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 125, null, 23, 7.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 126, null, 33, 2.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 127, null, 34, 2.7m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 128, null, 7, 25.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 129, null, 8, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 130, null, 9, 22.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 131, null, 10, 19.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 133, null, 22, 9.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 134, null, 23, 7.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 135, null, 33, 2.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 136, null, 34, 2.9m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 137, null, 7, 26.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 138, null, 8, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 139, null, 9, 19.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 140, null, 10, 19.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 142, null, 22, 9.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 143, null, 23, 8.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 144, null, 33, 3.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 145, null, 34, 2.1m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 146, null, 7, 23.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 147, null, 8, 24.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 148, null, 9, 20.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 149, null, 10, 20.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 151, null, 22, 8.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 152, null, 23, 8.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 153, null, 33, 3.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 154, null, 34, 2.3m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 157, null, 7, 24.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 158, null, 8, 25.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 159, null, 9, 21.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 160, null, 10, 17.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 162, null, 22, 8.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 163, null, 23, 8.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 164, null, 33, 3.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 165, null, 34, 2.5m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 168, null, 7, 25.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 169, null, 8, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 170, null, 9, 21.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 171, null, 10, 18.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 173, null, 22, 9.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 174, null, 23, 7.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 175, null, 33, 2.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 176, null, 34, 2.7m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 179, null, 7, 25.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 180, null, 8, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 181, null, 9, 22.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 182, null, 10, 19.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 184, null, 22, 9.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 185, null, 23, 7.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 186, null, 33, 2.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 187, null, 34, 2.9m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 190, null, 7, 26.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 191, null, 8, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 192, null, 9, 19.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 193, null, 10, 19.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 195, null, 22, 9.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 196, null, 23, 8.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 197, null, 33, 3.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 198, null, 34, 2.1m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 201, null, 7, 23.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 202, null, 8, 24.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 203, null, 9, 20.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 204, null, 10, 20.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 206, null, 22, 8.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 207, null, 23, 8.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 208, null, 33, 3.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 209, null, 34, 2.3m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 212, null, 7, 24.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 213, null, 8, 25.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 214, null, 9, 21.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 215, null, 10, 17.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 217, null, 22, 8.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 218, null, 23, 8.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 219, null, 33, 3.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 220, null, 34, 2.5m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 223, null, 7, 25.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 224, null, 8, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 225, null, 9, 21.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 226, null, 10, 18.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 228, null, 22, 9.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 229, null, 23, 7.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 230, null, 33, 2.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 231, null, 34, 2.7m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 234, null, 7, 25.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 235, null, 8, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 236, null, 9, 22.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 237, null, 10, 19.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 239, null, 22, 9.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 240, null, 23, 7.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 241, null, 33, 2.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 242, null, 34, 2.9m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 245, null, 7, 26.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 246, null, 8, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 247, null, 9, 19.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 248, null, 10, 19.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 250, null, 22, 9.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 251, null, 23, 8.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 252, null, 33, 3.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 253, null, 34, 2.1m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 256, null, 7, 23.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 257, null, 8, 24.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 258, null, 9, 20.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 259, null, 10, 20.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 261, null, 22, 8.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 262, null, 23, 8.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 263, null, 33, 3.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 264, null, 34, 2.3m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 267, null, 7, 24.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 268, null, 8, 25.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 269, null, 9, 21.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 270, null, 10, 17.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 272, null, 22, 8.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 273, null, 23, 8.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 274, null, 33, 3.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 275, null, 34, 2.5m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 278, null, 7, 25.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 279, null, 8, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 280, null, 9, 21.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 281, null, 10, 18.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 283, null, 22, 9.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 284, null, 23, 7.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 285, null, 33, 2.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 286, null, 34, 2.7m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 289, null, 7, 25.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 290, null, 8, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 291, null, 9, 22.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 292, null, 10, 19.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 294, null, 22, 9.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 295, null, 23, 7.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 296, null, 33, 2.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 297, null, 34, 2.9m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 300, null, 7, 26.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 301, null, 8, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 302, null, 9, 19.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 303, null, 10, 19.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 305, null, 22, 9.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 306, null, 23, 8.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 307, null, 33, 3.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 308, null, 34, 2.1m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 311, null, 7, 23.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 312, null, 8, 24.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 313, null, 9, 20.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 314, null, 10, 20.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 316, null, 22, 8.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 317, null, 23, 8.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 318, null, 33, 3.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 319, null, 34, 2.3m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 322, null, 7, 24.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 323, null, 8, 25.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 324, null, 9, 21.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 325, null, 10, 17.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 327, null, 22, 8.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 328, null, 23, 8.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 329, null, 33, 3.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 330, null, 34, 2.5m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 333, null, 7, 25.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 334, null, 8, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 335, null, 9, 21.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 336, null, 10, 18.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 338, null, 22, 9.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 339, null, 23, 7.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 340, null, 33, 2.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 341, null, 34, 2.7m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 344, null, 7, 25.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 345, null, 8, 23.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 346, null, 9, 22.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 347, null, 10, 19.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 349, null, 22, 9.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 350, null, 23, 7.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 351, null, 33, 2.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 352, null, 34, 2.9m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 355, null, 7, 26.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 356, null, 8, 24.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 357, null, 9, 19.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 358, null, 10, 19.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 360, null, 22, 9.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 361, null, 23, 8.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 362, null, 33, 3.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 363, null, 34, 2.1m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 366, null, 7, 23.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 367, null, 8, 24.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 368, null, 9, 20.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 369, null, 10, 20.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 371, null, 22, 8.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 372, null, 23, 8.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 373, null, 33, 3.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 374, null, 34, 2.3m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 377, null, 7, 24.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 378, null, 8, 25.2m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 379, null, 9, 21.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 380, null, 10, 17.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 382, null, 22, 8.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 383, null, 23, 8.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 384, null, 33, 3.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 385, null, 34, 2.5m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 388, null, 7, 25.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 389, null, 8, 22.8m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 390, null, 9, 21.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 391, null, 10, 18.4m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 393, null, 22, 9.0m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 394, null, 23, 7.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 395, null, 33, 2.6m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 396, null, 34, 2.7m, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Ilanlar",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Ilanlar",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Ilanlar",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "SaglikKayitlari",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Satislar",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Satislar",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Satislar",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Satislar",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 264);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 265);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 266);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 267);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 268);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 269);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 270);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 274);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 275);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 276);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 277);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 278);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 279);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 280);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 284);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 285);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 286);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 287);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 288);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 289);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 290);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 294);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 295);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 296);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 297);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 298);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 299);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 300);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 304);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 305);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 306);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 307);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 308);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 309);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 310);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 314);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 315);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 316);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 317);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 318);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 319);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 320);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 324);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 325);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 326);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 327);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 328);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 329);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 330);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 333);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 334);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 335);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 336);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 337);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 338);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 339);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 340);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 341);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 342);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 343);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 344);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 345);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 346);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 347);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 348);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 349);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 350);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 354);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 355);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 356);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 357);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 358);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 359);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 360);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 361);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 362);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 363);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 364);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 365);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 366);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 367);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 368);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 369);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 370);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 372);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 373);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 374);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 375);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 376);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 377);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 378);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 379);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 380);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 381);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 382);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 383);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 384);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 385);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 386);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 387);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 388);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 389);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 390);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 391);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 392);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 393);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 394);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 395);

            migrationBuilder.DeleteData(
                table: "SutKayitlari",
                keyColumn: "Id",
                keyValue: 396);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Ilanlar",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Ilanlar",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Ilanlar",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Ilanlar",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Ciftlikler",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Hayvanlar",
                keyColumn: "Id",
                keyValue: 37);
        }
    }
}
