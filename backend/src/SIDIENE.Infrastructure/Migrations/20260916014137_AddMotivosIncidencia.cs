using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SIDIENE.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMotivosIncidencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Incidencias_Estado",
                table: "Incidencias");

            migrationBuilder.DropColumn(
                name: "Motivo",
                table: "Incidencias");

            migrationBuilder.AlterColumn<string>(
                name: "NivelSeveridad",
                table: "Incidencias",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Incidencias",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "PENDIENTE",
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20,
                oldDefaultValue: "PENDIENTE");

            migrationBuilder.AddColumn<int>(
                name: "MotivoId",
                table: "Incidencias",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "MotivosIncidencia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NivelSeveridad = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MotivosIncidencia", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "MotivosIncidencia",
                columns: new[] { "Id", "Activo", "Categoria", "Codigo", "Descripcion", "NivelSeveridad", "Orden" },
                values: new object[,]
                {
                    { 1, true, "Asistencia", "INASIST_INJUST", "Inasistencia injustificada al Centro Escolar", "Leve", 1 },
                    { 2, true, "Asistencia", "INCUMPLIR_HORARIO", "Incumplir con el horario escolar, estando en la escuela", "Leve", 2 },
                    { 3, true, "Asistencia", "RETRASO", "Retraso en la llegada al Centro Escolar o a las clases, sin justificación", "Leve", 3 },
                    { 4, true, "Conducta", "INTERRUMPIR_CLASE", "Interrumpir injustificadamente el desarrollo de la clase", "Leve", 4 },
                    { 5, true, "Tecnología", "USO_DISPOSITIVOS", "Usar sin autorización del docente objetos, equipos, materiales o dispositivos tecnológicos para fines no educativos", "Leve", 5 },
                    { 6, true, "Conducta", "AREAS_NO_CORRESP", "Permanecer en áreas que no correspondan a su actividad escolar", "Leve", 6 },
                    { 7, true, "Académico", "DESHONESTIDAD_ACAD", "Incurrir en conductas de deshonestidad académica", "Leve", 7 },
                    { 8, true, "Instalaciones", "DANIO_INVOLUNTARIO", "Dañar o hacer mal uso involuntario de materiales educativos, instalaciones o mobiliario escolar", "Moderado", 10 },
                    { 9, true, "Tecnología", "USO_EQUIPOS_ESCUELA", "Hacer uso sin autorización de computadoras, teléfonos, tabletas u otros equipos de la escuela", "Moderado", 11 },
                    { 10, true, "Conducta", "PORTAR_OBJETOS", "Portar objetos que perturben el proceso educativo o atenten contra la seguridad escolar", "Moderado", 12 },
                    { 11, true, "Conducta", "INTERRUMPIR_RUIDO", "Interrumpir la clase con ruido excesivo, gritos, aventar objetos o salir sin autorización", "Moderado", 13 },
                    { 12, true, "Instalaciones", "ACTIVAR_ALARMAS", "Activar injustificadamente alarmas y extintores contra incendios", "Moderado", 14 },
                    { 13, true, "Conducta", "ACTIVIDADES_SIN_AUT", "Realizar o promover actividades en nombre de la Escuela sin autorización de la Dirección", "Moderado", 15 },
                    { 14, true, "Asistencia", "INGRESO_FUERA_HOR", "Ingresar a la Escuela fuera del horario escolar sin permiso de la autoridad", "Moderado", 16 },
                    { 15, true, "Asistencia", "SALIDA_SIN_AUT", "Salir del Centro Escolar sin autorización de la autoridad escolar", "Moderado", 17 },
                    { 16, true, "Tecnología", "DELITOS_INFORMATIC", "Uso de internet para irrumpir la seguridad de cuentas, plataformas o sistemas oficiales", "Moderado", 18 },
                    { 17, true, "Conducta", "FALSA_AMENAZA", "Realizar falsa amenaza de bomba o situación que ponga en riesgo la seguridad escolar", "Moderado", 19 },
                    { 18, true, "Conducta", "INFO_FALSA", "Dar información falsa o engañar al personal escolar para alterar documentos o justificar faltas", "Moderado", 20 },
                    { 19, true, "Conducta", "TOMAR_PERTENENCIAS", "Tomar o hacer uso de las pertenencias de otros sin autorización de los propietarios", "Moderado", 21 },
                    { 20, true, "Conducta", "LENGUAJE_IRRESP", "Utilizar lenguaje o gestos irrespetuosos, obscenos, vulgares, lascivos o insultantes", "Grave", 30 },
                    { 21, true, "Conducta", "DISCRIMINACION", "Insultar, acosar, hostigar o descalificar por raza, apariencia, etnia, religión, identidad sexual o discapacidad", "Grave", 31 },
                    { 22, true, "Instalaciones", "VANDALISMO", "Realizar actos de vandalismo, pintar o causar daño intencional a bienes de la escuela o de terceros", "Grave", 32 },
                    { 23, true, "Instalaciones", "PROVOCAR_INCENDIO", "Provocar la combustión de objetos o riesgo de incendio", "Grave", 33 },
                    { 24, true, "Conducta", "INTIMIDACION_CIBER", "Planear, participar u ordenar actos de intimidación, acoso o violencia cibernética", "Grave", 34 },
                    { 25, true, "Conducta", "DIFUNDIR_MATERIAL", "Colocar o distribuir escritos, gráficos o videos con contenido violento u obsceno", "Grave", 35 },
                    { 26, true, "Conducta", "CONDUCTA_SEXUAL", "Realizar conductas de connotación sexual en contra de cualquier integrante de la Comunidad escolar", "MuyGrave", 40 },
                    { 27, true, "Conducta", "PROVOCAR_LESIONES", "Provocar o producir lesiones o heridas a cualquier integrante de la Comunidad escolar", "MuyGrave", 41 },
                    { 28, true, "Conducta", "AGRESION_FISICA_PSI", "Agredir física o psicológicamente a cualquier integrante de la Comunidad escolar", "MuyGrave", 42 },
                    { 29, true, "Conducta", "SUSTANCIAS_TOXICAS", "Poseer, consumir, vender o distribuir sustancias tóxico-adictivas, alcohol o medicamentos sin prescripción", "MuyGrave", 43 },
                    { 30, true, "Conducta", "PORTAR_ARMAS", "Poseer o usar arma blanca, arma de fuego o instrumento que ponga en riesgo la integridad", "MuyGrave", 44 },
                    { 31, true, "Conducta", "REINCIDENCIA", "Reincidir en la comisión de conductas graves contra la armonía de la Comunidad escolar", "MuyGrave", 45 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_MotivoId",
                table: "Incidencias",
                column: "MotivoId");

            migrationBuilder.CreateIndex(
                name: "IX_MotivosIncidencia_Codigo",
                table: "MotivosIncidencia",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MotivosIncidencia_NivelSeveridad",
                table: "MotivosIncidencia",
                column: "NivelSeveridad");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidencias_MotivosIncidencia_MotivoId",
                table: "Incidencias",
                column: "MotivoId",
                principalTable: "MotivosIncidencia",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidencias_MotivosIncidencia_MotivoId",
                table: "Incidencias");

            migrationBuilder.DropTable(
                name: "MotivosIncidencia");

            migrationBuilder.DropIndex(
                name: "IX_Incidencias_MotivoId",
                table: "Incidencias");

            migrationBuilder.DropColumn(
                name: "MotivoId",
                table: "Incidencias");

            migrationBuilder.AlterColumn<string>(
                name: "NivelSeveridad",
                table: "Incidencias",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Incidencias",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                defaultValue: "PENDIENTE",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldDefaultValue: "PENDIENTE");

            migrationBuilder.AddColumn<string>(
                name: "Motivo",
                table: "Incidencias",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_Estado",
                table: "Incidencias",
                column: "Estado");
        }
    }
}
