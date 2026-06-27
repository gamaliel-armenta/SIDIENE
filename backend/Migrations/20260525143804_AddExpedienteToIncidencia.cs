using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddExpedienteToIncidencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExpedienteId",
                table: "Incidencias",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_ExpedienteId",
                table: "Incidencias",
                column: "ExpedienteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidencias_Expedientes_ExpedienteId",
                table: "Incidencias",
                column: "ExpedienteId",
                principalTable: "Expedientes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidencias_Expedientes_ExpedienteId",
                table: "Incidencias");

            migrationBuilder.DropIndex(
                name: "IX_Incidencias_ExpedienteId",
                table: "Incidencias");

            migrationBuilder.DropColumn(
                name: "ExpedienteId",
                table: "Incidencias");
        }
    }
}
