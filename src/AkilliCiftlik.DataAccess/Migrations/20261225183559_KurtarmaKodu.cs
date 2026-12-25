using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AkilliCiftlik.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class KurtarmaKodu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "KurtarmaOzeti",
                table: "Kullanicilar",
                type: "TEXT",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KurtarmaOzeti",
                table: "Kullanicilar");
        }
    }
}
