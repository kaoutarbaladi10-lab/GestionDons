using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionDons.Migrations
{
    /// <inheritdoc />
    public partial class AddTelephoneObjet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Telephone",
                table: "Objets",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Telephone",
                table: "Objets");
        }
    }
}
