using Microsoft.EntityFrameworkCore;
using SportReserve.Servidor.Models;

namespace SportReserve.Servidor.Datos
{
    /// <summary>
    /// CAPA DE NEGOCIO Y ACCESO A DATOS.
    /// Contiene todas las reglas (horario, fechas pasadas, instalaciones activas...) y lee/escribe
    /// la base de datos a través de Entity Framework Core. TODO es asíncrono (async/await).
    ///
    /// ======================= GESTIÓN DEL RECURSO COMPARTIDO =======================
    /// El recurso compartido es la BASE DE DATOS: todas las peticiones de todos los clientes
    /// leen y escriben en las mismas tablas, y ASP.NET atiende cada petición en un hilo distinto.
    ///
    /// Peligro (condición de carrera): dos usuarios reservan la misma pista, día y hora a la vez.
    ///   Petición A: ¿está libre? → SÍ          Petición B: ¿está libre? → SÍ
    ///   Petición A: INSERT                     Petición B: INSERT   → ¡doble reserva!
    ///
    /// Se protege con DOS capas:
    ///   1) SemaphoreSlim (lo visto en clase): solo UNA petición a la vez puede ejecutar
    ///      "comprobar + guardar" de reservas. Es como un lock, pero admite await.
    ///      Es "static" porque AlmacenDatos se crea de nuevo en cada petición (Scoped):
    ///      el semáforo tiene que ser el MISMO para todas.
    ///   2) Índice único en la base de datos (InstalacionId, Fecha, Hora): aunque el semáforo
    ///      se desactive o haya varios servidores, la base de datos rechaza la segunda reserva.
    /// ===============================================================================
    /// </summary>
    public class AlmacenDatos
    {
        public const int HoraApertura = 9;
        public const int HoraCierre = 21;

        private static readonly SemaphoreSlim semaforo = new SemaphoreSlim(1, 1);

        private readonly SportReserveContext db;
        private readonly ILogger<AlmacenDatos> log;
        private readonly bool usarSemaforo;

        public AlmacenDatos(SportReserveContext db, IConfiguration configuracion, ILogger<AlmacenDatos> log)
        {
            this.db = db;
            this.log = log;
            usarSemaforo = configuracion.GetValue("Concurrencia:UsarSemaforo", true);
        }

        /// <summary>
        /// Ejecuta una operación de escritura de reservas en exclusión mutua.
        /// await WaitAsync() espera su turno SIN bloquear el hilo; finally garantiza que se libera.
        /// </summary>
        private async Task<T> EnExclusionAsync<T>(Func<Task<T>> operacion)
        {
            if (usarSemaforo) await semaforo.WaitAsync();
            try
            {
                return await operacion();
            }
            finally
            {
                if (usarSemaforo) semaforo.Release();
            }
        }

        // ===============================
        // GESTIÓN DE INSTALACIONES
        // ===============================

        public Task<List<Instalacion>> ObtenerInstalacionesAsync() =>
            db.Instalaciones.AsNoTracking().OrderBy(i => i.Id).ToListAsync();

        public Task<Instalacion?> ObtenerInstalacionAsync(int id) =>
            db.Instalaciones.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);

        public async Task<Instalacion> CrearInstalacionAsync(Instalacion instalacion)
        {
            ValidarInstalacion(instalacion);
            instalacion.Id = 0;                         // el Id lo pone la base de datos
            instalacion.Nombre = instalacion.Nombre.Trim();
            instalacion.PrecioHora = Math.Round(instalacion.PrecioHora, 2);   // céntimos
            db.Instalaciones.Add(instalacion);
            await db.SaveChangesAsync();                // INSERT INTO Instalaciones ...
            log.LogInformation("Instalación creada: {Id} {Nombre}", instalacion.Id, instalacion.Nombre);
            return instalacion;
        }

        public async Task<Instalacion> ModificarInstalacionAsync(int id, Instalacion datos)
        {
            Instalacion actual = await db.Instalaciones.FindAsync(id)
                ?? throw new KeyNotFoundException("La instalación no existe.");

            ValidarInstalacion(datos);
            actual.Nombre = datos.Nombre.Trim();
            actual.Tipo = datos.Tipo;
            actual.PrecioHora = Math.Round(datos.PrecioHora, 2);
            actual.Activa = datos.Activa;

            await db.SaveChangesAsync();                // UPDATE Instalaciones SET ... WHERE Id = id
            return actual;
        }

        public async Task EliminarInstalacionAsync(int id)
        {
            Instalacion instalacion = await db.Instalaciones.FindAsync(id)
                ?? throw new KeyNotFoundException("La instalación no existe.");

            if (await db.Reservas.AnyAsync(r => r.InstalacionId == id))
                throw new InvalidOperationException("No se puede eliminar una instalación con reservas.");

            db.Instalaciones.Remove(instalacion);
            await db.SaveChangesAsync();                // DELETE FROM Instalaciones WHERE Id = id
        }

        private static void ValidarInstalacion(Instalacion instalacion)
        {
            if (string.IsNullOrWhiteSpace(instalacion.Nombre))
                throw new ArgumentException("Debes indicar un nombre.");
            if (instalacion.Nombre.Trim().Length > 60)
                throw new ArgumentException("El nombre no puede tener más de 60 caracteres.");
            if (instalacion.PrecioHora < 0)
                throw new ArgumentException("El precio no puede ser negativo.");
            if (!Enum.IsDefined(typeof(TipoInstalacion), instalacion.Tipo))
                throw new ArgumentException("El tipo de instalación no es válido.");
        }

        // ===============================
        // GESTIÓN DE RESERVAS
        // ===============================

        public Task<List<Reserva>> ObtenerReservasAsync(string? usuario)
        {
            IQueryable<Reserva> consulta = db.Reservas.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(usuario))
            {
                string buscado = usuario.Trim().ToLower();
                consulta = consulta.Where(r => r.Usuario.ToLower() == buscado);   // WHERE lower(Usuario) = ...
            }

            return consulta.OrderBy(r => r.Fecha).ThenBy(r => r.Hora).ToListAsync();
        }

        public Task<Reserva?> ObtenerReservaAsync(int id) =>
            db.Reservas.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);

        public async Task<List<Franja>> ObtenerDisponibilidadAsync(int instalacionId, DateOnly fecha, int? excluirReserva)
        {
            Instalacion instalacion = await db.Instalaciones.AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == instalacionId)
                ?? throw new KeyNotFoundException("La instalación no existe.");

            // Horas ya ocupadas ese día (una sola consulta a la base de datos)
            List<int> ocupadas = await db.Reservas.AsNoTracking()
                .Where(r => r.InstalacionId == instalacionId && r.Fecha == fecha && r.Id != excluirReserva)
                .Select(r => r.Hora)
                .ToListAsync();

            var franjas = new List<Franja>();
            for (int hora = HoraApertura; hora < HoraCierre; hora++)
            {
                bool pasada = fecha.ToDateTime(new TimeOnly(hora, 0)) <= DateTime.Now;
                franjas.Add(new Franja
                {
                    Hora = hora,
                    Disponible = instalacion.Activa && !ocupadas.Contains(hora) && !pasada
                });
            }
            return franjas;
        }

        public Task<Reserva> CrearReservaAsync(Reserva reserva) =>
            EnExclusionAsync(async () =>
            {
                // 1) COMPROBAR (pista activa, horario, no en el pasado, franja libre)
                Instalacion instalacion = await ValidarReservaAsync(reserva, excluirReserva: null);

                // 2) MODIFICAR
                reserva.Id = 0;
                reserva.Usuario = reserva.Usuario.Trim();
                reserva.Precio = instalacion.PrecioHora;
                db.Reservas.Add(reserva);
                await GuardarReservaAsync(reserva);      // INSERT INTO Reservas ...

                log.LogInformation("Reserva {Id}: {Usuario} · instalación {Inst} · {Fecha:dd/MM/yyyy} {Hora:00}:00",
                    reserva.Id, reserva.Usuario, reserva.InstalacionId, reserva.Fecha, reserva.Hora);
                return reserva;
            });

        public Task<Reserva> ModificarReservaAsync(int id, Reserva datos) =>
            EnExclusionAsync(async () =>
            {
                Reserva actual = await db.Reservas.FindAsync(id)
                    ?? throw new KeyNotFoundException("La reserva no existe.");

                if (!string.Equals(actual.Usuario, datos.Usuario?.Trim(), StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("El usuario no coincide.");

                if (actual.Fecha.ToDateTime(new TimeOnly(actual.Hora, 0)) <= DateTime.Now)
                    throw new InvalidOperationException("No se puede modificar una reserva pasada.");

                Instalacion instalacion = await ValidarReservaAsync(datos, excluirReserva: id);

                actual.InstalacionId = datos.InstalacionId;
                actual.Fecha = datos.Fecha;
                actual.Hora = datos.Hora;
                actual.Precio = instalacion.PrecioHora;
                await GuardarReservaAsync(actual);       // UPDATE Reservas SET ...
                return actual;
            });

        public async Task EliminarReservaAsync(int id)
        {
            Reserva reserva = await db.Reservas.FindAsync(id)
                ?? throw new KeyNotFoundException("La reserva no existe.");

            db.Reservas.Remove(reserva);
            await db.SaveChangesAsync();                // DELETE FROM Reservas WHERE Id = id
        }

        /// <summary>
        /// Guarda los cambios. Si la base de datos rechaza la fila por el índice único
        /// (otra petición ha reservado la misma franja justo antes), lo convertimos en un 409.
        /// </summary>
        private async Task GuardarReservaAsync(Reserva reserva)
        {
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                db.Entry(reserva).State = EntityState.Detached;   // descartamos el cambio fallido
                log.LogWarning("Conflicto detectado por la BASE DE DATOS (índice único): {Mensaje}",
                    ex.InnerException?.Message ?? ex.Message);
                throw new InvalidOperationException("La instalación ya está reservada.");
            }
        }

        private async Task<Instalacion> ValidarReservaAsync(Reserva reserva, int? excluirReserva)
        {
            if (string.IsNullOrWhiteSpace(reserva.Usuario))
                throw new ArgumentException("Debes indicar un usuario.");
            if (reserva.Usuario.Trim().Length > 40)
                throw new ArgumentException("El usuario no puede tener más de 40 caracteres.");
            if (reserva.Hora < HoraApertura || reserva.Hora >= HoraCierre)
                throw new ArgumentException($"Horario fuera de apertura ({HoraApertura}:00 a {HoraCierre}:00).");
            if (reserva.Fecha.ToDateTime(new TimeOnly(reserva.Hora, 0)) <= DateTime.Now)
                throw new ArgumentException("No se puede reservar en el pasado.");

            Instalacion instalacion = await db.Instalaciones.AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == reserva.InstalacionId)
                ?? throw new KeyNotFoundException("La instalación no existe.");

            if (!instalacion.Activa)
                throw new InvalidOperationException("La instalación no está activa.");

            bool ocupada = await db.Reservas.AnyAsync(r =>
                r.InstalacionId == reserva.InstalacionId &&
                r.Fecha == reserva.Fecha &&
                r.Hora == reserva.Hora &&
                r.Id != excluirReserva);

            if (ocupada)
                throw new InvalidOperationException("La instalación ya está reservada.");

            return instalacion;
        }
    }
}
