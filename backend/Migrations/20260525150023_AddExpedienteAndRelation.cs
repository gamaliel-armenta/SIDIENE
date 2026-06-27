using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddExpedienteAndRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expedientes_Students_EstudianteCurp",
                table: "Expedientes");

            migrationBuilder.DropIndex(
                name: "IX_Expedientes_EstudianteCurp",
                table: "Expedientes");

            migrationBuilder.DropColumn(
                name: "EstudianteCurp",
                table: "Expedientes");

            migrationBuilder.CreateIndex(
                name: "IX_Expedientes_IdEstudiante",
                table: "Expedientes",
                column: "IdEstudiante");

            migrationBuilder.AddForeignKey(
                name: "FK_Expedientes_Students_IdEstudiante",
                table: "Expedientes",
                column: "IdEstudiante",
                principalTable: "Students",
                principalColumn: "Curp",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expedientes_Students_IdEstudiante",
                table: "Expedientes");

            migrationBuilder.DropIndex(
                name: "IX_Expedientes_IdEstudiante",
                table: "Expedientes");

            migrationBuilder.AddColumn<string>(
                name: "EstudianteCurp",
                table: "Expedientes",
                type: "nvarchar(18)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Expedientes_EstudianteCurp",
                table: "Expedientes",
                column: "EstudianteCurp");

            migrationBuilder.AddForeignKey(
                name: "FK_Expedientes_Students_EstudianteCurp",
                table: "Expedientes",
                column: "EstudianteCurp",
                principalTable: "Students",
                principalColumn: "Curp",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
