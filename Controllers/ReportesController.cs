using Microsoft.AspNetCore.Mvc;
using Parcial2DDA.Services;

namespace Parcial2DDA.Controllers
{
    [ApiController]
    [Route("reportes")]
    public class ReportesController : ControllerBase
    {
        private readonly ReportesServices _services;

        public ReportesController(ReportesServices services)
        {
            _services = services;
        }

        [HttpGet("total")]
        public IActionResult TotalCompras()
        {
            int total = _services.TotalCompras();

            return Ok(new { totalComprasCompletadas = total });
        }

        [HttpGet("producto_mas_vendido")]
        public IActionResult ProductoMasVendido()
        {
            var (codigoBarras, titulo, cantidad) = _services.ProductoMasVendido();

            return Ok(new { codigoBarras = codigoBarras, titulo = titulo, cantidad = cantidad });
        }

        [HttpGet("compra_mas_larga")]
        public ActionResult GetCompraMasLarga()
        {
            var resultadoMayorTiempo = _services.CompraMasLarga();

            return Ok(new { compraMasLarga = resultadoMayorTiempo });
        }

        [HttpGet("compras_por_dia/{fecha}")]
        public IActionResult ComprasPorDia(DateTime fecha)
        {
            var resultado = _services.ComprasPorDia(fecha);
            return Ok(resultado);
        }
    }
}
