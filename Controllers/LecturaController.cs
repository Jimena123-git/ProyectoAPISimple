using Microsoft.AspNetCore.Mvc;
using Parcial2DDA.Dto;
using Parcial2DDA.Services;

namespace Parcial2DDA.Controllers
{
    [ApiController]
    [Route("lecturas")]
    public class LecturaController : ControllerBase
    {
        private readonly LecturaServices _services;

        public LecturaController(LecturaServices services)
        {
            _services = services;
        }

        [HttpPost]
        public IActionResult RegistrarLectura([FromBody] LecturaDto dto)
        {
            var resultado = _services.RegistrarLectura(dto);

            return Ok(resultado);
        }

        

    }
}
