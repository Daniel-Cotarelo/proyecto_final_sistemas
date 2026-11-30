using System.Text.Json;
using SportReserve.Servidor.Models;

namespace SportReserve.Servidor.Datos
{
    public class AlmacenDatos
    {
        private readonly string ruta;
        private readonly object bloqueo = new object();

        private readonly JsonSerializerOptions opciones =
            new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

        public AlmacenDatos(IWebHostEnvironment entorno)
        {
            ruta = Path.Combine(
                entorno.ContentRootPath,
                "Datos",
                "datos.json");

            Directory.CreateDirectory(
                Path.GetDirectoryName(ruta)!);

            lock (bloqueo)
            {
                if (!File.Exists(ruta))
                {
                    EstadoDatos datos = new EstadoDatos();

                    datos.Instalaciones.Add(new Instalacion
                    {
                        Id = 1,
                        Nombre = "Pista de pádel 1",
                        Tipo = TipoInstalacion.Padel,
                        PrecioHora = 12
                    });

                    datos.Instalaciones.Add(new Instalacion
                    {
                        Id = 2,
                        Nombre = "Pista de tenis 1",
                        Tipo = TipoInstalacion.Tenis,
                        PrecioHora = 10
                    });

                    datos.Instalaciones.Add(new Instalacion
                    {
                        Id = 3,
                        Nombre = "Campo de fútbol 1",
                        Tipo = TipoInstalacion.Futbol,
                        PrecioHora = 30
                    });

                    datos.Instalaciones.Add(new Instalacion
                    {
                        Id = 4,
                        Nombre = "Pista de baloncesto 1",
                        Tipo = TipoInstalacion.Baloncesto,
                        PrecioHora = 15
                    });

                    Guardar(datos);
                }
            }
        }

        // Leer el recurso compartido.
        private EstadoDatos Cargar()
        {
            string json = File.ReadAllText(ruta);

            return JsonSerializer.Deserialize<EstadoDatos>(
                json, opciones)
                ?? throw new InvalidDataException(
                    "Archivo de datos no válido.");
        }

        // Guardar el recurso compartido.
        private void Guardar(EstadoDatos datos)
        {
            string json = JsonSerializer.Serialize(
                datos, opciones);

            string temporal = ruta + ".tmp";

            File.WriteAllText(temporal, json);
            File.Move(temporal, ruta, true);
        }

        // ===============================
        // GESTIÓN DE INSTALACIONES
        // ===============================

        public List<Instalacion> ObtenerInstalaciones()
        {
            lock (bloqueo)
            {
                return Cargar().Instalaciones;
            }
        }

        public Instalacion CrearInstalacion(
            Instalacion instalacion)
        {
            lock (bloqueo)
            {
                EstadoDatos datos = Cargar();

                ValidarInstalacion(instalacion);

                int mayorId = datos.Instalaciones.Count == 0
                    ? 0
                    : datos.Instalaciones.Max(i => i.Id);

                instalacion.Id = Math.Max(
                    datos.SiguienteIdInstalacion,
                    mayorId + 1);

                datos.SiguienteIdInstalacion =
                    instalacion.Id + 1;

                datos.Instalaciones.Add(instalacion);

                Guardar(datos);

                return instalacion;
            }
        }

        public Instalacion ModificarInstalacion(
            int id, Instalacion instalacion)
        {
            lock (bloqueo)
            {
                EstadoDatos datos = Cargar();

                Instalacion? actual =
                    datos.Instalaciones.Find(i => i.Id == id);

                if (actual == null)
                {
                    throw new KeyNotFoundException(
                        "La instalación no existe.");
                }

                ValidarInstalacion(instalacion);

                actual.Nombre = instalacion.Nombre;
                actual.Tipo = instalacion.Tipo;
                actual.PrecioHora = instalacion.PrecioHora;
                actual.Activa = instalacion.Activa;

                Guardar(datos);

                return actual;
            }
        }

        public void EliminarInstalacion(int id)
        {
            lock (bloqueo)
            {
                EstadoDatos datos = Cargar();

                Instalacion? instalacion =
                    datos.Instalaciones.Find(i => i.Id == id);

                if (instalacion == null)
                {
                    throw new KeyNotFoundException(
                        "La instalación no existe.");
                }

                bool tieneReservas = datos.Reservas.Exists(
                    r => r.InstalacionId == id);

                if (tieneReservas)
                {
                    throw new InvalidOperationException(
                        "No se puede eliminar una instalación con reservas.");
                }

                datos.Instalaciones.Remove(instalacion);

                Guardar(datos);
            }
        }

        private void ValidarInstalacion(
            Instalacion instalacion)
        {
            if (string.IsNullOrWhiteSpace(instalacion.Nombre))
            {
                throw new ArgumentException(
                    "Debes indicar un nombre.");
            }

            if (instalacion.PrecioHora < 0)
            {
                throw new ArgumentException(
                    "El precio no puede ser negativo.");
            }

            if (!Enum.IsDefined(
                typeof(TipoInstalacion), instalacion.Tipo))
            {
                throw new ArgumentException(
                    "El tipo de instalación no es válido.");
            }
        }

        // ===============================
        // GESTIÓN DE RESERVAS
        // ===============================

        public List<Reserva> ObtenerReservas()
        {
            lock (bloqueo)
            {
                return Cargar().Reservas;
            }
        }

        public Reserva CrearReserva(Reserva reserva)
        {
            lock (bloqueo)
            {
                EstadoDatos datos = Cargar();

                Instalacion instalacion =
                    ValidarReserva(datos, reserva);

                reserva.Id = datos.SiguienteIdReserva;
                datos.SiguienteIdReserva++;

                reserva.Precio = instalacion.PrecioHora;

                datos.Reservas.Add(reserva);

                Guardar(datos);

                return reserva;
            }
        }

        public List<Franja> ObtenerDisponibilidad(
            int instalacionId, DateOnly fecha,
            int? excluirReserva = null)
        {
            lock (bloqueo)
            {
                EstadoDatos datos = Cargar();

                Instalacion? instalacion =
                    datos.Instalaciones.Find(
                        i => i.Id == instalacionId);

                if (instalacion == null)
                {
                    throw new KeyNotFoundException(
                        "La instalación no existe.");
                }

                List<Franja> franjas = new List<Franja>();

                for (int hora = 9; hora < 21; hora++)
                {
                    bool ocupada = datos.Reservas.Exists(r =>
                        r.InstalacionId == instalacionId
                        && r.Fecha == fecha
                        && r.Hora == hora
                        && r.Id != excluirReserva);

                    bool pasada = fecha.ToDateTime(
                        new TimeOnly(hora, 0)) <= DateTime.Now;

                    franjas.Add(new Franja
                    {
                        Hora = hora,
                        Disponible = instalacion.Activa
                            && !ocupada && !pasada
                    });
                }

                return franjas;
            }
        }

        public Reserva ModificarReserva(
            int id, Reserva reserva)
        {
            lock (bloqueo)
            {
                EstadoDatos datos = Cargar();

                Reserva? actual = datos.Reservas.Find(
                    r => r.Id == id);

                if (actual == null)
                {
                    throw new KeyNotFoundException(
                        "La reserva no existe.");
                }

                if (!string.Equals(actual.Usuario,
                    reserva.Usuario,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "El usuario no coincide.");
                }

                if (actual.Fecha.ToDateTime(
                    new TimeOnly(actual.Hora, 0))
                    <= DateTime.Now)
                {
                    throw new InvalidOperationException(
                        "No se puede modificar una reserva pasada.");
                }

                Instalacion instalacion =
                    ValidarReserva(datos, reserva, id);

                actual.InstalacionId = reserva.InstalacionId;
                actual.Fecha = reserva.Fecha;
                actual.Hora = reserva.Hora;
                actual.Precio = instalacion.PrecioHora;

                Guardar(datos);

                return actual;
            }
        }

        public void EliminarReserva(int id)
        {
            lock (bloqueo)
            {
                EstadoDatos datos = Cargar();

                Reserva? reserva = datos.Reservas.Find(
                    r => r.Id == id);

                if (reserva == null)
                {
                    throw new KeyNotFoundException(
                        "La reserva no existe.");
                }

                datos.Reservas.Remove(reserva);

                Guardar(datos);
            }
        }

        private Instalacion ValidarReserva(
            EstadoDatos datos, Reserva reserva,
            int? excluirReserva = null)
        {
            if (string.IsNullOrWhiteSpace(reserva.Usuario))
            {
                throw new ArgumentException(
                    "Debes indicar un usuario.");
            }

            if (reserva.Hora < 9 || reserva.Hora >= 21)
            {
                throw new ArgumentException(
                    "Horario fuera de apertura.");
            }

            if (reserva.Fecha.ToDateTime(
                new TimeOnly(reserva.Hora, 0))
                <= DateTime.Now)
            {
                throw new ArgumentException(
                    "No se puede reservar en el pasado.");
            }

            Instalacion? instalacion =
                datos.Instalaciones.Find(
                    i => i.Id == reserva.InstalacionId);

            if (instalacion == null)
            {
                throw new KeyNotFoundException(
                    "La instalación no existe.");
            }

            if (!instalacion.Activa)
            {
                throw new InvalidOperationException(
                    "La instalación no está activa.");
            }

            bool ocupada = datos.Reservas.Exists(r =>
                r.InstalacionId == reserva.InstalacionId
                && r.Fecha == reserva.Fecha
                && r.Hora == reserva.Hora
                && r.Id != excluirReserva);

            if (ocupada)
            {
                throw new InvalidOperationException(
                    "La instalación ya está reservada.");
            }

            return instalacion;
        }
    }
}