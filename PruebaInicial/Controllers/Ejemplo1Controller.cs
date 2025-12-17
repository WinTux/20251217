using Microsoft.AspNetCore.Mvc;

namespace PruebaInicial.Controllers
{
    [Route("api/ejemplo1")] // https://localhost:7147/api/ejemplo1
    public class Ejemplo1Controller : Controller
    {
        [HttpGet("prueba1")] // https://localhost:7147/api/ejemplo1/prueba1
        [Produces("text/plain")]
        public async Task<IActionResult> prueba1()
        {
            try
            {
                return Ok("Esta es una prueba");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("prueba2")] // http://localhost:puerto/api/ejemplo1/prueba2
        [Produces("text/html")]
        public async Task<IActionResult> prueba2()
        {
            try
            {
                return Ok("<h2><b><i>Esta es otra prueba.</i></b></h2>");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("prueba3/{usuario}")] // http://localhost:puerto/api/ejemplo1/prueba3/{nombre}
        public async Task<IActionResult> prueba3(string usuario)
        {
            try
            {
                return Ok("Buenas noches Sr. "+ usuario);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
