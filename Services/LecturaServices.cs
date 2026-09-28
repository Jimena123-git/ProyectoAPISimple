using Parcial2DDA.Data;
using Parcial2DDA.Dto;

namespace Parcial2DDA.Services
{
    public class LecturaServices
    {
        private readonly AppDbContext _dbContext;

        public LecturaServices(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        private class CatalogoProductos
        {
            public string CodigoBarras { get; internal set; }
            public string Titulo { get; internal set; }
            public int Peso { get; internal set; }
        }

        List<CatalogoProductos> catalogoProductos = new List<CatalogoProductos>
        {
            new CatalogoProductos { CodigoBarras = "7734567890123", Titulo = "Leche entera 1 L", Peso = 1030 },
            new CatalogoProductos { CodigoBarras = "7734567890124", Titulo = "Arroz 1 kg", Peso = 1000 },
            new CatalogoProductos { CodigoBarras = "7734567890125", Titulo = "Yerba mate 1 kg", Peso = 1050 },
            new CatalogoProductos { CodigoBarras = "7734567890126", Titulo = "Fideos tirabuzon 500g", Peso = 510 }
        };
        
        public string RegistrarLectura(LecturaDto dto)
        {
            var lecturaAnterior = _dbContext.Lecturas
                .Where(l => l.CajaId == dto.CajaId)
                .OrderByDescending(l => l.FechaHora)
                .FirstOrDefault();

            if (lecturaAnterior == null)
            {
                if (dto.Peso > 0)
                {
                    return "Aceptado: Producto agregado correctamente";
                }
                else
                {
                    return "Ignorado: No se detectó cambio de peso";
                }
            }

            var diferenciaPeso = dto.Peso - lecturaAnterior.Peso;

            if (diferenciaPeso > 0)
            {
                var producto = _dbContext.Productos
                    .FirstOrDefault(p => p.CodigoBarras == dto.CodigoBarras);

                if (producto == null)
                {
                    return "Rechazado: Producto no existe en el catálogo";
                }

                if (Math.Abs(diferenciaPeso - producto.Peso) <= 10)
                {
                    return "Aceptado: Producto agregado correctamente";
                }
                else
                {
                    return "Rechazado: Aumento de peso no coincide con el peso del producto escaneado";
                }
            }
            else if (diferenciaPeso < 0 && dto.Peso > 0)
            {
                return "Ignorado: No se detectó cambio de peso";
            }
            else if (dto.Peso == 0)
            {
                return "Finalizada: Caja vacía";
            }

            return "Ignorado: No se detectó cambio de peso";
        }

    }
}
