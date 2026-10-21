using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIDIENE.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIncidenciasExpedientesCanalizaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Canalizaciones",
                columns: table => new
                {
                    Folio = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    EstudianteCurp = table.Column<string>(type: "varchar(18)", unicode: false, maxLength: 18, nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Departamento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PersonaRecibe = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Estado = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false, defaultValue: "REGISTRADA"),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaUltimaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Canalizaciones", x => x.Folio);
                    table.ForeignKey(
                        name: "FK_Canalizaciones_Estudiantes_EstudianteCurp",
                        column: x => x.EstudianteCurp,
                        principalTable: "Estudiantes",
                        principalColumn: "Curp",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Expedientes",
                columns: table => new
                {
                    Folio = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    EstudianteCurp = table.Column<string>(type: "varchar(18)", unicode: false, maxLength: 18, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expedientes", x => x.Folio);
                    table.ForeignKey(
                        name: "FK_Expedientes_Estudiantes_EstudianteCurp",
                        column: x => x.EstudianteCurp,
                        principalTable: "Estudiantes",
                        principalColumn: "Curp",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Incidencias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EstudianteCurp = table.Column<string>(type: "varchar(18)", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    NivelSeveridad = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Estado = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false, defaultValue: "PENDIENTE"),
                    PersonalRegistro = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incidencias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Incidencias_Estudiantes_EstudianteCurp",
                        column: x => x.EstudianteCurp,
                        principalTable: "Estudiantes",
                        principalColumn: "Curp",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventosCanalizacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CanalizacionFolio = table.Column<string>(type: "varchar(20)", nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Tipo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventosCanalizacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventosCanalizacion_Canalizaciones_CanalizacionFolio",
                        column: x => x.CanalizacionFolio,
                        principalTable: "Canalizaciones",
                        principalColumn: "Folio",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Acuerdos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Estatus = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false, defaultValue: "ABIERTO"),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IncidenciaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Acuerdos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Acuerdos_Incidencias_IncidenciaId",
                        column: x => x.IncidenciaId,
                        principalTable: "Incidencias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Acuerdos_IncidenciaId",
                table: "Acuerdos",
                column: "IncidenciaId");

            migrationBuilder.CreateIndex(
                name: "IX_Canalizaciones_Estado",
                table: "Canalizaciones",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Canalizaciones_EstudianteCurp",
                table: "Canalizaciones",
                column: "EstudianteCurp");

            migrationBuilder.CreateIndex(
                name: "IX_EventosCanalizacion_CanalizacionFolio",
                table: "EventosCanalizacion",
                column: "CanalizacionFolio");

            migrationBuilder.CreateIndex(
                name: "IX_Expedientes_EstudianteCurp",
                table: "Expedientes",
                column: "EstudianteCurp",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_Estado",
                table: "Incidencias",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_EstudianteCurp",
                table: "Incidencias",
                column: "EstudianteCurp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Acuerdos");

            migrationBuilder.DropTable(
                name: "EventosCanalizacion");

            migrationBuilder.DropTable(
                name: "Expedientes");

            migrationBuilder.DropTable(
                name: "Incidencias");

            migrationBuilder.DropTable(
                name: "Canalizaciones");
        }
    }
}
