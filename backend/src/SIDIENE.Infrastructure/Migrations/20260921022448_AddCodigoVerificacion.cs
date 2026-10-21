using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIDIENE.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCodigoVerificacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) Agregar columnas como NULLABLE
            migrationBuilder.AddColumn<string>(
                name: "CodigoVerificacion",
                table: "Incidencias",
                type: "varchar(32)",
                unicode: false,
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoVerificacion",
                table: "Expedientes",
                type: "varchar(32)",
                unicode: false,
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoVerificacion",
                table: "Canalizaciones",
                type: "varchar(32)",
                unicode: false,
                maxLength: 32,
                nullable: true);

            // 2) Rellenar con GUIDs SIN guiones (REPLACE corrige el error 8170)
            migrationBuilder.Sql(@"
        UPDATE Incidencias
        SET CodigoVerificacion = LOWER(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''))
        WHERE CodigoVerificacion IS NULL;

        UPDATE Expedientes
        SET CodigoVerificacion = LOWER(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''))
        WHERE CodigoVerificacion IS NULL;

        UPDATE Canalizaciones
        SET CodigoVerificacion = LOWER(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''))
        WHERE CodigoVerificacion IS NULL;
    ");

            // 3) Hacer las columnas NOT NULL
            migrationBuilder.AlterColumn<string>(
                name: "CodigoVerificacion",
                table: "Incidencias",
                type: "varchar(32)",
                unicode: false,
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(32)",
                oldUnicode: false,
                oldMaxLength: 32,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CodigoVerificacion",
                table: "Expedientes",
                type: "varchar(32)",
                unicode: false,
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(32)",
                oldUnicode: false,
                oldMaxLength: 32,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CodigoVerificacion",
                table: "Canalizaciones",
                type: "varchar(32)",
                unicode: false,
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(32)",
                oldUnicode: false,
                oldMaxLength: 32,
                oldNullable: true);

            // 4) Crear los índices únicos
            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_CodigoVerificacion",
                table: "Incidencias",
                column: "CodigoVerificacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Expedientes_CodigoVerificacion",
                table: "Expedientes",
                column: "CodigoVerificacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Canalizaciones_CodigoVerificacion",
                table: "Canalizaciones",
                column: "CodigoVerificacion",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Incidencias_CodigoVerificacion",
                table: "Incidencias");

            migrationBuilder.DropIndex(
                name: "IX_Expedientes_CodigoVerificacion",
                table: "Expedientes");

            migrationBuilder.DropIndex(
                name: "IX_Canalizaciones_CodigoVerificacion",
                table: "Canalizaciones");

            migrationBuilder.DropColumn(
                name: "CodigoVerificacion",
                table: "Incidencias");

            migrationBuilder.DropColumn(
                name: "CodigoVerificacion",
                table: "Expedientes");

            migrationBuilder.DropColumn(
                name: "CodigoVerificacion",
                table: "Canalizaciones");
        }
    }
}
