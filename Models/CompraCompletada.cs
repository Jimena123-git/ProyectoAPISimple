namespace Parcial2DDA.Models
{
    public class CompraCompletada
    {
        public int Id { get; set; }
        public string CajaId { get; set; }
        public string CodigoBarras { get; set; }
        public DateTime FechaHora { get; set; }
        public int CantidadProcutos { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public string Titulo { get; set; }
    }
}
