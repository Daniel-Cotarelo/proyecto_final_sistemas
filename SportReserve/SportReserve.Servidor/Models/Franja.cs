namespace SportReserve.Servidor.Models
{
    /// <summary>Una hora del día y si se puede reservar o no.</summary>
    public class Franja
    {
        /// <summary>Hora de inicio (9 a 20).</summary>
        public int Hora { get; set; }

        /// <summary>True si está libre, la instalación está activa y la hora no ha pasado.</summary>
        public bool Disponible { get; set; }
    }
}
