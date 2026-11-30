using SportReserve.Servidor.Models;

namespace SportReserve.Servidor.Datos
{
    public class EstadoDatos
    {
        public List<Instalacion> Instalaciones { get; set; }
            = new List<Instalacion>();

        public List<Reserva> Reservas { get; set; }
            = new List<Reserva>();

        public int SiguienteIdReserva { get; set; } = 1;

        public int SiguienteIdInstalacion { get; set; } = 5;
    }
}