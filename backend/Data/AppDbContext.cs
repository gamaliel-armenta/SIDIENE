using Microsoft.EntityFrameworkCore;
using SidieneApi.Models;

namespace SidieneApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<Parentesco> Parentescos { get; set; }
        public DbSet<Tutor> Tutors { get; set; }
        public DbSet<TutorEstudiante> TutorEstudiantes { get; set; }
        public DbSet<Incidencia> Incidencias { get; set; }
        public DbSet<Acuerdo> Acuerdos { get; set; }
        public DbSet<Expediente> Expedientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de clave primaria compuesta para TutorEstudiante
            modelBuilder.Entity<TutorEstudiante>()
                .HasKey(te => new { te.CurpTutor, te.CurpEstudiante });

            // Relaciones
            modelBuilder.Entity<TutorEstudiante>()
                .HasOne(te => te.Tutor)
                .WithMany(t => t.Estudiantes)
                .HasForeignKey(te => te.CurpTutor);

            modelBuilder.Entity<TutorEstudiante>()
                .HasOne(te => te.Estudiante)
                .WithMany(s => s.Tutores)
                .HasForeignKey(te => te.CurpEstudiante);

            modelBuilder.Entity<Incidencia>()
                .HasOne(i => i.Estudiante)
                .WithMany(s => s.Incidencias)
                .HasForeignKey(i => i.IdEstudiante);

            modelBuilder.Entity<Incidencia>()
                .HasOne(i => i.Personal)
                .WithMany(s => s.Incidencias)
                .HasForeignKey(i => i.IdPersonal);

            modelBuilder.Entity<Acuerdo>()
                .HasOne(a => a.Incidencia)
                .WithMany(i => i.Acuerdos)
                .HasForeignKey(a => a.IncidenciaId);

            // Índices y restricciones adicionales
            modelBuilder.Entity<Student>().HasIndex(s => s.Curp).IsUnique();
            modelBuilder.Entity<Staff>().HasIndex(s => s.Curp).IsUnique();
            modelBuilder.Entity<Tutor>().HasIndex(t => t.Curp).IsUnique();
        }
    }
}