using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HastaneOtomasyonu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RandevuTarihEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IptalDurumu",
                table: "Randevular");

            migrationBuilder.RenameColumn(
                name: "RandevuTarihi",
                table: "Randevular",
                newName: "Tarih");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Tarih",
                table: "Randevular",
                newName: "RandevuTarihi");

            migrationBuilder.AddColumn<bool>(
                name: "IptalDurumu",
                table: "Randevular",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
