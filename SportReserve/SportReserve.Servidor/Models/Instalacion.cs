namespace SportReserve.Servidor.Models
{
    /// <summary>
    /// Una instalación deportiva que se puede reservar (pista, campo...).
    /// Se guarda en la tabla <c>Instalaciones</c> de la base de datos.
    /// </summary>
    public class Instalacion
    {
        /// <summary>Identificador (lo asigna la base de datos).</summary>
        public int Id { get; set; }

        /// <summary>Nombre visible, por ejemplo "Pista de pádel 1".</summary>
        public string Nombre { get; set; } = "";

        /// <summary>Deporte de la instalación.</summary>
        public TipoInstalacion Tipo { get; set; }

        /// <summary>Precio de una hora de reserva, en euros.</summary>
        public decimal PrecioHora { get; set; }

        /// <summary>Si es false, la instalación no admite reservas (por ejemplo, en mantenimiento).</summary>
        public bool Activa { get; set; } = true;
    }
}
