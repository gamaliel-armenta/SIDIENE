using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIDIENE.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Estudiantes",
                columns: table => new
                {
                    Curp = table.Column<string>(type: "varchar(18)", unicode: false, maxLength: 18, nullable: false),
                    Nombres = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApellidoPaterno = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApellidoMaterno = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Grado = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: false),
                    Grupo = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: false),
                    Estado = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false, defaultValue: "ACTIVO"),
                    AnioInicio = table.Column<int>(type: "int", nullable: false),
                    AnioFin = table.Column<int>(type: "int", nullable: false),
                    Tecnologia = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FechaIngreso = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estudiantes", x => x.Curp);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_Grado_Grupo",
                table: "Estudiantes",
                columns: new[] { "Grado", "Grupo" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Estudiantes");
        }
    }
}
