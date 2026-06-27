using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Parentescos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parentescos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Staff",
                columns: table => new
                {
                    Curp = table.Column<string>(type: "nvarchar(18)", maxLength: 18, nullable: false),
                    Nombres = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApellidoPaterno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ApellidoMaterno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Estatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Contrasenia = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staff", x => x.Curp);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Curp = table.Column<string>(type: "nvarchar(18)", maxLength: 18, nullable: false),
                    Nombres = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApellidoPaterno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ApellidoMaterno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Grado = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    Grupo = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    AnioIngreso = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    AnioEgreso = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    Estatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Curp);
                });

            migrationBuilder.CreateTable(
                name: "Tutors",
                columns: table => new
                {
                    Curp = table.Column<string>(type: "nvarchar(18)", maxLength: 18, nullable: false),
                    Nombres = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApellidoPaterno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ApellidoMaterno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ParentescoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tutors", x => x.Curp);
                    table.ForeignKey(
                        name: "FK_Tutors_Parentescos_ParentescoId",
                        column: x => x.ParentescoId,
                        principalTable: "Parentescos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Expedientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEstudiante = table.Column<string>(type: "nvarchar(18)", maxLength: 18, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstudianteCurp = table.Column<string>(type: "nvarchar(18)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expedientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Expedientes_Students_EstudianteCurp",
                        column: x => x.EstudianteCurp,
                        principalTable: "Students",
                        principalColumn: "Curp",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Incidencias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEstudiante = table.Column<string>(type: "nvarchar(18)", maxLength: 18, nullable: false),
                    IdPersonal = table.Column<string>(type: "nvarchar(18)", maxLength: 18, nullable: false),
                    NivelSeveridad = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incidencias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Incidencias_Staff_IdPersonal",
                        column: x => x.IdPersonal,
                        principalTable: "Staff",
                        principalColumn: "Curp",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Incidencias_Students_IdEstudiante",
                        column: x => x.IdEstudiante,
                        principalTable: "Students",
                        principalColumn: "Curp",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TutorEstudiante",
                columns: table => new
                {
                    CurpTutor = table.Column<string>(type: "nvarchar(18)", nullable: false),
                    CurpEstudiante = table.Column<string>(type: "nvarchar(18)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TutorEstudiante", x => new { x.CurpTutor, x.CurpEstudiante });
                    table.ForeignKey(
                        name: "FK_TutorEstudiante_Students_CurpEstudiante",
                        column: x => x.CurpEstudiante,
                        principalTable: "Students",
                        principalColumn: "Curp",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TutorEstudiante_Tutors_CurpTutor",
                        column: x => x.CurpTutor,
                        principalTable: "Tutors",
                        principalColumn: "Curp",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Acuerdos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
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
                name: "IX_Expedientes_EstudianteCurp",
                table: "Expedientes",
                column: "EstudianteCurp");

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_IdEstudiante",
                table: "Incidencias",
                column: "IdEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_IdPersonal",
                table: "Incidencias",
                column: "IdPersonal");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_Curp",
                table: "Staff",
                column: "Curp",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_Curp",
                table: "Students",
                column: "Curp",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TutorEstudiante_CurpEstudiante",
                table: "TutorEstudiante",
                column: "CurpEstudiante");

            migrationBuilder.CreateIndex(
                name: "IX_Tutors_Curp",
                table: "Tutors",
                column: "Curp",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tutors_ParentescoId",
                table: "Tutors",
                column: "ParentescoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Acuerdos");

            migrationBuilder.DropTable(
                name: "Expedientes");

            migrationBuilder.DropTable(
                name: "TutorEstudiante");

            migrationBuilder.DropTable(
                name: "Incidencias");

            migrationBuilder.DropTable(
                name: "Tutors");

            migrationBuilder.DropTable(
                name: "Staff");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Parentescos");
        }
    }
}
