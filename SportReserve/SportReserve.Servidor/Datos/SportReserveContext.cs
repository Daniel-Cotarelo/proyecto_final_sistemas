using Microsoft.EntityFrameworkCore;
using SportReserve.Servidor.Models;

namespace SportReserve.Servidor.Datos
{
    /// <summary>
    /// CONTEXTO DE ENTITY FRAMEWORK CORE = la base de datos vista desde C#.
    ///
    /// Cada DbSet es una tabla:
    ///   Instalaciones  →  tabla "Instalaciones"
    ///   Reservas       →  tabla "Reservas"
    ///
    /// La base de datos es SQLite: un único fichero (Datos/sportreserve.db) que se crea
    /// automáticamente al arrancar el servidor (ver Program.cs → EnsureCreatedAsync).
    ///
    /// IMPORTANTE: un DbContext NO se puede usar desde varios hilos a la vez. Por eso se registra
    /// como "Scoped": ASP.NET crea uno nuevo para cada petición HTTP, con su propia conexión.
    /// </summary>
    public class SportReserveContext : DbContext
    {
        public SportReserveContext(DbContextOptions<SportReserveContext> opciones)
            : base(opciones)
        {
        }

        public DbSet<Instalacion> Instalaciones => Set<Instalacion>();

        public DbSet<Reserva> Reservas => Set<Reserva>();

        /// <summary>Aquí se definen las tablas, las reglas y los datos iniciales.</summary>
        protected override void OnModelCreating(ModelBuilder modelo)
        {
            // ---------- Tabla Instalaciones ----------
            modelo.Entity<Instalacion>(tabla =>
            {
                tabla.HasKey(i => i.Id);
                tabla.Property(i => i.Nombre).IsRequired().HasMaxLength(60);
                tabla.Property(i => i.Tipo).HasConversion<string>();   // se guarda "Padel" en vez de 0
            });

            // ---------- Tabla Reservas ----------
            modelo.Entity<Reserva>(tabla =>
            {
                tabla.HasKey(r => r.Id);
                tabla.Property(r => r.Usuario).IsRequired().HasMaxLength(40);

                // Clave foránea: cada reserva apunta a una instalación que existe.
                // Restrict = la base de datos NO deja borrar una instalación que tenga reservas.
                tabla.HasOne<Instalacion>()
                     .WithMany()
                     .HasForeignKey(r => r.InstalacionId)
                     .OnDelete(DeleteBehavior.Restrict);

                // ★ REGLA CLAVE DEL RECURSO COMPARTIDO ★
                // No puede haber dos reservas de la misma instalación, el mismo día, a la misma hora.
                // Aunque lleguen dos peticiones exactamente a la vez, la base de datos aceptará
                // la primera y rechazará la segunda (DbUpdateException → el servidor responde 409).
                tabla.HasIndex(r => new { r.InstalacionId, r.Fecha, r.Hora })
                     .IsUnique()
                     .HasDatabaseName("IX_Reserva_Unica");
            });

            // ---------- Datos iniciales (solo se insertan al crear la base de datos) ----------
            modelo.Entity<Instalacion>().HasData(
                new Instalacion { Id = 1, Nombre = "Pista de pádel 1", Tipo = TipoInstalacion.Padel, PrecioHora = 12, Activa = true },
                new Instalacion { Id = 2, Nombre = "Pista de tenis 1", Tipo = TipoInstalacion.Tenis, PrecioHora = 10, Activa = true },
                new Instalacion { Id = 3, Nombre = "Campo de fútbol 1", Tipo = TipoInstalacion.Futbol, PrecioHora = 30, Activa = true },
                new Instalacion { Id = 4, Nombre = "Pista de baloncesto 1", Tipo = TipoInstalacion.Baloncesto, PrecioHora = 15, Activa = true });
        }
    }
}
