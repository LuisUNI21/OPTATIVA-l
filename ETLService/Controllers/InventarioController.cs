using Microsoft.AspNetCore.Mvc;
using ETLService.Models;

namespace ETLService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventarioController : ControllerBase
    {
        // GET: api/inventario
        [HttpGet]
        public IActionResult GetStock()
        {
            
            return Ok(new { message = "Listado de stock actual consultado correctamente" });
        }

        // POST: api/inventario/movimiento
        [HttpPost("movimiento")]
        public IActionResult RegistrarMovimiento([FromBody] object movimiento)
        {
            return Ok(new { message = "Entrada/Salida de bodega registrada" });
        }
    }
}