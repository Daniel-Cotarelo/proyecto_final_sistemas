namespace SportReserve.Servidor.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public int InstalacionId { get; set; }
        public string Usuario { get; set; } = "";
        public DateOnly Fecha { get; set; }
        public int Hora { get; set; }
        public decimal Precio { get; set; }
    }
}