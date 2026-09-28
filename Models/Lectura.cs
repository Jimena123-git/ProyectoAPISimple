namespace Parcial2DDA.Models
{
    public class Lectura
    {
        public int Id { get; set; }
        public string CajaId { get; set; }
        public string CodigoBarras { get; set; }
        public int Peso { get; set; }
        public DateTime FechaHora { get; set; }
    }
}
