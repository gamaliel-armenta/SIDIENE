using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIDIENE.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFolioIncidencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Folio",
                table: "Incidencias",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_Folio",
                table: "Incidencias",
                column: "Folio",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Incidencias_Folio",
                table: "Incidencias");

            migrationBuilder.DropColumn(
                name: "Folio",
                table: "Incidencias");
        }
    }
}
