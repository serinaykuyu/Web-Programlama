using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebProjesi.Migrations
{
    /// <inheritdoc />
    public partial class VeterinerHizmetDuzenleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Id",
                table: "VeterinerHizmetler");

            migrationBuilder.AddColumn<string>(
                name: "Irk",
                table: "EvcilHayvanlar",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Irk",
                table: "EvcilHayvanlar");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "VeterinerHizmetler",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
