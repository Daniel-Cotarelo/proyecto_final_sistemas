namespace SportReserve.Servidor.Models
{
    /// <summary>
    /// Reserva de una instalación para una hora concreta de un día.
    /// Se guarda en la tabla <c>Reservas</c>. La base de datos impide que existan
    /// dos reservas con la misma instalación, fecha y hora (índice único).
    /// </summary>
    public class Reserva
    {
        /// <summary>Identificador (lo asigna la base de datos).</summary>
        public int Id { get; set; }

        /// <summary>Instalación reservada.</summary>
        public int InstalacionId { get; set; }

        /// <summary>Nombre del usuario que reserva.</summary>
        public string Usuario { get; set; } = "";

        /// <summary>Día de la reserva (formato aaaa-mm-dd).</summary>
        public DateOnly Fecha { get; set; }

        /// <summary>Hora de inicio (de 9 a 20; cada reserva dura una hora).</summary>
        public int Hora { get; set; }

        /// <summary>Precio cobrado (lo calcula el servidor a partir de la instalación).</summary>
        public decimal Precio { get; set; }
    }
}
