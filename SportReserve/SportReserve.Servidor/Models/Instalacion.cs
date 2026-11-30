namespace SportReserve.Servidor.Models
{
    public class Instalacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public TipoInstalacion Tipo { get; set; }
        public decimal PrecioHora { get; set; }
        public bool Activa { get; set; } = true;
    }
}