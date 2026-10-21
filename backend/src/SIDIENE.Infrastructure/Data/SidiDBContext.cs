using Microsoft.EntityFrameworkCore;
using SIDIENE.Domain.Entities;

namespace SIDIENE.Infrastructure.Data;

public class SidiDbContext : DbContext
{
    public SidiDbContext(DbContextOptions<SidiDbContext> options) : base(options) { }

    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Personal> Personal => Set<Personal>();
    public DbSet<Parentesco> Parentescos => Set<Parentesco>();
    public DbSet<Tutor> Tutores => Set<Tutor>();
    public DbSet<TutorEstudiante> TutoresEstudiantes => Set<TutorEstudiante>();
    public DbSet<Incidencia> Incidencias => Set<Incidencia>();
    public DbSet<Acuerdo> Acuerdos => Set<Acuerdo>();
    public DbSet<Expediente> Expedientes => Set<Expediente>();
    public DbSet<Canalizacion> Canalizaciones => Set<Canalizacion>();
    public DbSet<EventoCanalizacion> EventosCanalizacion => Set<EventoCanalizacion>();
    public DbSet<MotivoIncidencia> MotivosIncidencia => Set<MotivoIncidencia>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();


    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Estudiante>(e =>
        {
            e.HasKey(x => x.Curp);
            e.Property(x => x.Curp).HasMaxLength(18).IsUnicode(false);
            e.Property(x => x.Nombres).HasMaxLength(100);
            e.Property(x => x.ApellidoPaterno).HasMaxLength(100);
            e.Property(x => x.ApellidoMaterno).HasMaxLength(100);
            e.Property(x => x.Grado).HasMaxLength(2).IsUnicode(false);
            e.Property(x => x.Grupo).HasMaxLength(2).IsUnicode(false);
            e.Property(x => x.Estado).HasMaxLength(20).IsUnicode(false).HasDefaultValue("ACTIVO");
            e.Property(x => x.Tecnologia).HasMaxLength(50);
            e.HasIndex(x => new { x.Grado, x.Grupo });
        });

        mb.Entity<Personal>(e =>
        {
            e.HasKey(x => x.Curp);
            e.Property(x => x.Curp).HasMaxLength(18).IsUnicode(false);
            e.Property(x => x.Nombres).HasMaxLength(100).IsRequired();
            e.Property(x => x.ApellidoPaterno).HasMaxLength(100).IsRequired();
            e.Property(x => x.ApellidoMaterno).HasMaxLength(100);
            e.Property(x => x.Telefono).HasMaxLength(10).IsUnicode(false);
            e.Property(x => x.Correo).HasMaxLength(150).IsUnicode(false).IsRequired();
            e.Property(x => x.Rol).HasMaxLength(30).IsUnicode(false).IsRequired();
            e.Property(x => x.Estado).HasMaxLength(20).IsUnicode(false).HasDefaultValue("ACTIVO");

            e.HasIndex(x => x.Rol);
            e.HasIndex(x => x.Estado);
            e.HasIndex(x => x.Correo).IsUnique();

            e.Property(x => x.PasswordHash).HasMaxLength(200).IsRequired();
            e.Property(x => x.UltimoLogin);
        });

        // Parentesco
        mb.Entity<Parentesco>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Tipo).HasMaxLength(50).IsRequired();

            // Seed: valores iniciales del catálogo
            e.HasData(
                new Parentesco { Id = 1, Tipo = "Padre" },
                new Parentesco { Id = 2, Tipo = "Madre" },
                new Parentesco { Id = 3, Tipo = "Tutor Legal" }
            );
        });

        // Tutor
        mb.Entity<Tutor>(e =>
        {
            e.HasKey(x => x.Curp);
            e.Property(x => x.Curp).HasMaxLength(18).IsUnicode(false);
            e.Property(x => x.Nombres).HasMaxLength(100);
            e.Property(x => x.ApellidoPaterno).HasMaxLength(100);
            e.Property(x => x.ApellidoMaterno).HasMaxLength(100);
            e.Property(x => x.Telefono).HasMaxLength(10).IsUnicode(false);
            e.Property(x => x.Email).HasMaxLength(150).IsUnicode(false);

            e.HasOne(x => x.Parentesco)
            .WithMany(p => p.Tutores)
            .HasForeignKey(x => x.ParentescoId)
            .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => x.ParentescoId);
        });

        // TutorEstudiante (N:N)
        mb.Entity<TutorEstudiante>(e =>
        {
            e.HasKey(x => new { x.TutorCurp, x.EstudianteCurp });

            e.HasOne(x => x.Tutor)
            .WithMany(t => t.Estudiantes)
            .HasForeignKey(x => x.TutorCurp)
            .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Estudiante)
            .WithMany()
            .HasForeignKey(x => x.EstudianteCurp)
            .OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<Incidencia>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Descripcion).HasMaxLength(1000);
            e.Property(x => x.NivelSeveridad).HasMaxLength(20);
            e.Property(x => x.Estado).HasMaxLength(20).HasDefaultValue("PENDIENTE");
            e.Property(x => x.PersonalRegistro).HasMaxLength(200);

            e.HasOne(x => x.Estudiante)
            .WithMany()
            .HasForeignKey(x => x.EstudianteCurp)
            .OnDelete(DeleteBehavior.Cascade);

            // NUEVA relación con MotivoIncidencia
            e.HasOne(x => x.Motivo)
            .WithMany()
            .HasForeignKey(x => x.MotivoId)
            .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => x.EstudianteCurp);

            e.Property(x => x.Folio)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsRequired();

            e.HasIndex(x => x.Folio).IsUnique();

            e.Property(x => x.CodigoVerificacion)
    .HasMaxLength(32).IsUnicode(false).IsRequired();

            e.HasIndex(x => x.CodigoVerificacion).IsUnique();


        });

        mb.Entity<Acuerdo>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Descripcion).HasMaxLength(500).IsRequired();
            e.Property(x => x.Estatus).HasMaxLength(20).IsUnicode(false).HasDefaultValue("ABIERTO");

            e.HasOne(x => x.Incidencia)
             .WithMany(i => i.Acuerdos)
             .HasForeignKey(x => x.IncidenciaId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<Expediente>(e =>
        {
            e.HasKey(x => x.Folio);
            e.Property(x => x.Folio).HasMaxLength(20).IsUnicode(false);
            e.Property(x => x.EstudianteCurp).HasMaxLength(18).IsUnicode(false).IsRequired();

            e.HasOne(x => x.Estudiante)
            .WithMany()
            .HasForeignKey(x => x.EstudianteCurp)
            .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => x.EstudianteCurp).IsUnique();

            e.Property(x => x.CodigoVerificacion)
    .HasMaxLength(32).IsUnicode(false).IsRequired();

            e.HasIndex(x => x.CodigoVerificacion).IsUnique();
        });

        mb.Entity<Canalizacion>(e =>
        {
            e.HasKey(x => x.Folio);
            e.Property(x => x.Folio).HasMaxLength(20).IsUnicode(false);
            e.Property(x => x.EstudianteCurp).HasMaxLength(18).IsUnicode(false);
            e.Property(x => x.Motivo).HasMaxLength(200);
            e.Property(x => x.Departamento).HasMaxLength(100);
            e.Property(x => x.PersonaRecibe).HasMaxLength(150);
            e.Property(x => x.Estado).HasMaxLength(30).IsUnicode(false).HasDefaultValue("REGISTRADA");

            e.HasOne(x => x.Estudiante)
            .WithMany()
            .HasForeignKey(x => x.EstudianteCurp)
            .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => x.EstudianteCurp);
            e.HasIndex(x => x.Estado);

            e.Property(x => x.CodigoVerificacion)
            .HasMaxLength(32).IsUnicode(false).IsRequired();

            e.HasIndex(x => x.CodigoVerificacion).IsUnique();
        });

        mb.Entity<EventoCanalizacion>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Titulo).HasMaxLength(150);
            e.Property(x => x.Descripcion).HasMaxLength(500);
            e.Property(x => x.Tipo).HasMaxLength(20).IsUnicode(false);

            e.HasOne(x => x.Canalizacion)
            .WithMany(c => c.Timeline)
            .HasForeignKey(x => x.CanalizacionFolio)
            .OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<MotivoIncidencia>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Codigo).HasMaxLength(50).IsRequired();
            e.Property(x => x.Descripcion).HasMaxLength(300).IsRequired();
            e.Property(x => x.Categoria).HasMaxLength(50).IsRequired();
            e.Property(x => x.NivelSeveridad).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.Codigo).IsUnique();
            e.HasIndex(x => x.NivelSeveridad);
        });

        mb.Entity<MotivoIncidencia>().HasData(
            // ============================================================
            // LEVE
            // ============================================================
            new MotivoIncidencia { Id = 1, Codigo = "INASIST_INJUST", Descripcion = "Inasistencia injustificada al Centro Escolar", Categoria = "Asistencia", NivelSeveridad = "Leve", Orden = 1 },
            new MotivoIncidencia { Id = 2, Codigo = "INCUMPLIR_HORARIO", Descripcion = "Incumplir con el horario escolar, estando en la escuela", Categoria = "Asistencia", NivelSeveridad = "Leve", Orden = 2 },
            new MotivoIncidencia { Id = 3, Codigo = "RETRASO", Descripcion = "Retraso en la llegada al Centro Escolar o a las clases, sin justificación", Categoria = "Asistencia", NivelSeveridad = "Leve", Orden = 3 },
            new MotivoIncidencia { Id = 4, Codigo = "INTERRUMPIR_CLASE", Descripcion = "Interrumpir injustificadamente el desarrollo de la clase", Categoria = "Conducta", NivelSeveridad = "Leve", Orden = 4 },
            new MotivoIncidencia { Id = 5, Codigo = "USO_DISPOSITIVOS", Descripcion = "Usar sin autorización del docente objetos, equipos, materiales o dispositivos tecnológicos para fines no educativos", Categoria = "Tecnología", NivelSeveridad = "Leve", Orden = 5 },
            new MotivoIncidencia { Id = 6, Codigo = "AREAS_NO_CORRESP", Descripcion = "Permanecer en áreas que no correspondan a su actividad escolar", Categoria = "Conducta", NivelSeveridad = "Leve", Orden = 6 },
            new MotivoIncidencia { Id = 7, Codigo = "DESHONESTIDAD_ACAD", Descripcion = "Incurrir en conductas de deshonestidad académica", Categoria = "Académico", NivelSeveridad = "Leve", Orden = 7 },

            // ============================================================
            // MODERADO
            // ============================================================
            new MotivoIncidencia { Id = 8, Codigo = "DANIO_INVOLUNTARIO", Descripcion = "Dañar o hacer mal uso involuntario de materiales educativos, instalaciones o mobiliario escolar", Categoria = "Instalaciones", NivelSeveridad = "Moderado", Orden = 10 },
            new MotivoIncidencia { Id = 9, Codigo = "USO_EQUIPOS_ESCUELA", Descripcion = "Hacer uso sin autorización de computadoras, teléfonos, tabletas u otros equipos de la escuela", Categoria = "Tecnología", NivelSeveridad = "Moderado", Orden = 11 },
            new MotivoIncidencia { Id = 10, Codigo = "PORTAR_OBJETOS", Descripcion = "Portar objetos que perturben el proceso educativo o atenten contra la seguridad escolar", Categoria = "Conducta", NivelSeveridad = "Moderado", Orden = 12 },
            new MotivoIncidencia { Id = 11, Codigo = "INTERRUMPIR_RUIDO", Descripcion = "Interrumpir la clase con ruido excesivo, gritos, aventar objetos o salir sin autorización", Categoria = "Conducta", NivelSeveridad = "Moderado", Orden = 13 },
            new MotivoIncidencia { Id = 12, Codigo = "ACTIVAR_ALARMAS", Descripcion = "Activar injustificadamente alarmas y extintores contra incendios", Categoria = "Instalaciones", NivelSeveridad = "Moderado", Orden = 14 },
            new MotivoIncidencia { Id = 13, Codigo = "ACTIVIDADES_SIN_AUT", Descripcion = "Realizar o promover actividades en nombre de la Escuela sin autorización de la Dirección", Categoria = "Conducta", NivelSeveridad = "Moderado", Orden = 15 },
            new MotivoIncidencia { Id = 14, Codigo = "INGRESO_FUERA_HOR", Descripcion = "Ingresar a la Escuela fuera del horario escolar sin permiso de la autoridad", Categoria = "Asistencia", NivelSeveridad = "Moderado", Orden = 16 },
            new MotivoIncidencia { Id = 15, Codigo = "SALIDA_SIN_AUT", Descripcion = "Salir del Centro Escolar sin autorización de la autoridad escolar", Categoria = "Asistencia", NivelSeveridad = "Moderado", Orden = 17 },
            new MotivoIncidencia { Id = 16, Codigo = "DELITOS_INFORMATIC", Descripcion = "Uso de internet para irrumpir la seguridad de cuentas, plataformas o sistemas oficiales", Categoria = "Tecnología", NivelSeveridad = "Moderado", Orden = 18 },
            new MotivoIncidencia { Id = 17, Codigo = "FALSA_AMENAZA", Descripcion = "Realizar falsa amenaza de bomba o situación que ponga en riesgo la seguridad escolar", Categoria = "Conducta", NivelSeveridad = "Moderado", Orden = 19 },
            new MotivoIncidencia { Id = 18, Codigo = "INFO_FALSA", Descripcion = "Dar información falsa o engañar al personal escolar para alterar documentos o justificar faltas", Categoria = "Conducta", NivelSeveridad = "Moderado", Orden = 20 },
            new MotivoIncidencia { Id = 19, Codigo = "TOMAR_PERTENENCIAS", Descripcion = "Tomar o hacer uso de las pertenencias de otros sin autorización de los propietarios", Categoria = "Conducta", NivelSeveridad = "Moderado", Orden = 21 },

            // ============================================================
            // GRAVE
            // ============================================================
            new MotivoIncidencia { Id = 20, Codigo = "LENGUAJE_IRRESP", Descripcion = "Utilizar lenguaje o gestos irrespetuosos, obscenos, vulgares, lascivos o insultantes", Categoria = "Conducta", NivelSeveridad = "Grave", Orden = 30 },
            new MotivoIncidencia { Id = 21, Codigo = "DISCRIMINACION", Descripcion = "Insultar, acosar, hostigar o descalificar por raza, apariencia, etnia, religión, identidad sexual o discapacidad", Categoria = "Conducta", NivelSeveridad = "Grave", Orden = 31 },
            new MotivoIncidencia { Id = 22, Codigo = "VANDALISMO", Descripcion = "Realizar actos de vandalismo, pintar o causar daño intencional a bienes de la escuela o de terceros", Categoria = "Instalaciones", NivelSeveridad = "Grave", Orden = 32 },
            new MotivoIncidencia { Id = 23, Codigo = "PROVOCAR_INCENDIO", Descripcion = "Provocar la combustión de objetos o riesgo de incendio", Categoria = "Instalaciones", NivelSeveridad = "Grave", Orden = 33 },
            new MotivoIncidencia { Id = 24, Codigo = "INTIMIDACION_CIBER", Descripcion = "Planear, participar u ordenar actos de intimidación, acoso o violencia cibernética", Categoria = "Conducta", NivelSeveridad = "Grave", Orden = 34 },
            new MotivoIncidencia { Id = 25, Codigo = "DIFUNDIR_MATERIAL", Descripcion = "Colocar o distribuir escritos, gráficos o videos con contenido violento u obsceno", Categoria = "Conducta", NivelSeveridad = "Grave", Orden = 35 },

            // ============================================================
            // MUY GRAVE
            // ============================================================
            new MotivoIncidencia { Id = 26, Codigo = "CONDUCTA_SEXUAL", Descripcion = "Realizar conductas de connotación sexual en contra de cualquier integrante de la Comunidad escolar", Categoria = "Conducta", NivelSeveridad = "MuyGrave", Orden = 40 },
            new MotivoIncidencia { Id = 27, Codigo = "PROVOCAR_LESIONES", Descripcion = "Provocar o producir lesiones o heridas a cualquier integrante de la Comunidad escolar", Categoria = "Conducta", NivelSeveridad = "MuyGrave", Orden = 41 },
            new MotivoIncidencia { Id = 28, Codigo = "AGRESION_FISICA_PSI", Descripcion = "Agredir física o psicológicamente a cualquier integrante de la Comunidad escolar", Categoria = "Conducta", NivelSeveridad = "MuyGrave", Orden = 42 },
            new MotivoIncidencia { Id = 29, Codigo = "SUSTANCIAS_TOXICAS", Descripcion = "Poseer, consumir, vender o distribuir sustancias tóxico-adictivas, alcohol o medicamentos sin prescripción", Categoria = "Conducta", NivelSeveridad = "MuyGrave", Orden = 43 },
            new MotivoIncidencia { Id = 30, Codigo = "PORTAR_ARMAS", Descripcion = "Poseer o usar arma blanca, arma de fuego o instrumento que ponga en riesgo la integridad", Categoria = "Conducta", NivelSeveridad = "MuyGrave", Orden = 44 },
            new MotivoIncidencia { Id = 31, Codigo = "REINCIDENCIA", Descripcion = "Reincidir en la comisión de conductas graves contra la armonía de la Comunidad escolar", Categoria = "Conducta", NivelSeveridad = "MuyGrave", Orden = 45 }
        );
        mb.Entity<PasswordResetToken>(e =>
        {
            e.ToTable("PasswordResetTokens");
            e.HasKey(x => x.Id);
            e.Property(x => x.Curp).HasMaxLength(18).IsRequired();
            e.Property(x => x.CodigoHash).HasMaxLength(128).IsRequired();
            e.HasIndex(x => new { x.Curp, x.CodigoHash });
            e.HasOne(x => x.Personal)
             .WithMany()
             .HasForeignKey(x => x.Curp)
             .HasPrincipalKey(p => p.Curp)
             .OnDelete(DeleteBehavior.Cascade);
        });


    }
}