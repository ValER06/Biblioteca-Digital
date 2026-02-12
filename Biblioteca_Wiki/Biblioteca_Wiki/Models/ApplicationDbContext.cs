using Microsoft.EntityFrameworkCore;
using Biblioteca_Wiki.Models;

namespace Biblioteca_Wiki.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // Tablas principales
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Administrador> Administradores { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Lugar> Lugares { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }
        public DbSet<Solicitud> Solicitudes { get; set; }
        public DbSet<Materia> Materias { get; set; }
        public DbSet<Rango> Rangos { get; set; }
        public DbSet<Editorial> Editoriales { get; set; }
        public DbSet<Ubicacion> Ubicaciones { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<Configuracion> Configuraciones { get; set; }
        public DbSet<Contacto> Contacto { get; set; }

        // Otros módulos
        public DbSet<Actividad> Actividades { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Favorito> Favoritos { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relación Favoritos
            modelBuilder.Entity<Favorito>()
                .HasOne(f => f.Usuario)
                .WithMany()
                .HasForeignKey(f => f.UsuarioId);

            modelBuilder.Entity<Favorito>()
                .HasOne(f => f.Libro)
                .WithMany()
                .HasForeignKey(f => f.LibroId);

            // Relación Prestamos
            modelBuilder.Entity<Prestamo>()
                .HasOne(p => p.Usuario)
                .WithMany()
                .HasForeignKey(p => p.UsuarioId);

            modelBuilder.Entity<Prestamo>()
                .HasOne(p => p.Libro)
                .WithMany()
                .HasForeignKey(p => p.LibroId);

            // Relación Solicitud
            modelBuilder.Entity<Solicitud>()
                .HasOne(s => s.Usuario)
                .WithMany()
                .HasForeignKey(s => s.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Solicitud>()
                .HasOne(s => s.Libro)
                .WithMany()
                .HasForeignKey(s => s.LibroId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
