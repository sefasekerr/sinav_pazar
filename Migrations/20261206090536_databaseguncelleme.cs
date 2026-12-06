using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sinav_pazar.Migrations
{
    /// <inheritdoc />
    public partial class databaseguncelleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Ad",
                table: "Kullanici",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Adres",
                table: "Kullanici",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KisaBilgi",
                table: "Kullanici",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Soyad",
                table: "Kullanici",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telefon",
                table: "Kullanici",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ikifaktor_aktifmi",
                table: "Kullanici",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ad",
                table: "Kullanici");

            migrationBuilder.DropColumn(
                name: "Adres",
                table: "Kullanici");

            migrationBuilder.DropColumn(
                name: "KisaBilgi",
                table: "Kullanici");

            migrationBuilder.DropColumn(
                name: "Soyad",
                table: "Kullanici");

            migrationBuilder.DropColumn(
                name: "Telefon",
                table: "Kullanici");

            migrationBuilder.DropColumn(
                name: "ikifaktor_aktifmi",
                table: "Kullanici");
        }
    }
}
