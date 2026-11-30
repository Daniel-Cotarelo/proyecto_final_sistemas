using Microsoft.AspNetCore.Mvc;
using SportReserve.Servidor.Models;
using SportReserve.Servidor.Datos;

namespace SportReserve.Servidor.Controllers
{
    [ApiController]
    [Route("api/instalaciones")]
    public class InstalacionesController : ControllerBase
    {
        private readonly AlmacenDatos almacen;

        public InstalacionesController(AlmacenDatos almacen)
        {
            this.almacen = almacen;
        }

        [HttpGet(Name = "ConsultarInstalaciones")]
        public ActionResult<List<Instalacion>> Get()
        {
            return Ok(almacen.ObtenerInstalaciones());
        }

        [HttpGet("{id:int}", Name = "ConsultarInstalacion")]
        [ProducesResponseType(typeof(Instalacion), 200)]
        [ProducesResponseType(404)]
        public ActionResult<Instalacion> GetPorId(int id)
        {
            Instalacion? instalacion =
                almacen.ObtenerInstalaciones()
                    .Find(i => i.Id == id);

            if (instalacion == null)
            {
                return NotFound();
            }

            return Ok(instalacion);
        }

        [HttpPost(Name = "CrearInstalacion")]
        [ProducesResponseType(typeof(Instalacion), 201)]
        [ProducesResponseType(400)]
        public ActionResult<Instalacion> Post(
            Instalacion instalacion)
        {
            try
            {
                Instalacion nueva =
                    almacen.CrearInstalacion(instalacion);

                return CreatedAtAction(
                    nameof(GetPorId),
                    new { id = nueva.Id },
                    nueva);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}", Name = "ModificarInstalacion")]
        [ProducesResponseType(typeof(Instalacion), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public ActionResult<Instalacion> Put(
            int id, Instalacion instalacion)
        {
            try
            {
                return Ok(almacen.ModificarInstalacion(
                    id, instalacion));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id:int}", Name = "EliminarInstalacion")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public IActionResult Delete(int id)
        {
            try
            {
                almacen.EliminarInstalacion(id);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}