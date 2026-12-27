using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionDons.Migrations
{
    /// <inheritdoc />
    public partial class AddStatutCompte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StatutCompte",
                table: "Utilisateurs",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatutCompte",
                table: "Utilisateurs");
        }
    }
}
