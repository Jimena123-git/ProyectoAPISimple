using Parcial2DDA.Data;

namespace Parcial2DDA.Services
{
    public class ReportesServices
    {
        private readonly AppDbContext _dbContext;

        public ReportesServices(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int TotalCompras()
        {
            var total = _dbContext.ComprasCompletadas.Count();

            return total;
        }

        public (string codigoBarras, string titulo, int cantidad) ProductoMasVendido()
        {
            var productoMasVendido = _dbContext.ComprasCompletadas
                .GroupBy(c => new { c.CodigoBarras, c.Titulo })
                .Select(g => new
                {
                    CodigoBarras = g.Key.CodigoBarras,
                    Titulo = g.Key.Titulo,
                    Cantidad = g.Sum(c => c.CantidadProcutos)
                })
                .OrderByDescending(p => p.Cantidad)
                .FirstOrDefault();

            if(productoMasVendido != null)
            {
                return (productoMasVendido.CodigoBarras, productoMasVendido.Titulo, productoMasVendido.Cantidad);
            }

            return ("", "", 0);
        }

        public string CompraMasLarga()
        {
            if (!_dbContext.ComprasCompletadas.Any())
            {
                return "0 minutos";
            }

            var mayorTiempo = _dbContext.ComprasCompletadas
                .ToList()
                .Max(m => m.Hasta - m.Desde);

            return $"{mayorTiempo.Hours} horas, {mayorTiempo.Minutes} minutos";
        }

        public object ComprasPorDia(DateTime fecha)
        {
            var compras = _dbContext.ComprasCompletadas
                    .Where(c => c.Desde.Date == fecha.Date)
                    .Select(c => new
                    {
                        cajaId = c.CajaId,
                        desde = c.Desde,
                        hasta = c.Hasta,
                        cantidadProcutos = c.CantidadProcutos,
                    }).ToList();

            return new
            {
                fecha = fecha.Date,
                compras = compras,
            };
        }
    }
}



