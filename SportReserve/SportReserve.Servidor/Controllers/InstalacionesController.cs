using Microsoft.AspNetCore.Mvc;
using SportReserve.Servidor.Datos;
using SportReserve.Servidor.Models;

namespace SportReserve.Servidor.Controllers
{
    /// <summary>
    /// API de INSTALACIONES (CRUD completo).
    /// El "Name" de cada atributo [HttpGet]/[HttpPost]... es el operationId de OpenAPI:
    /// el cliente generado tendrá un método con ese nombre (por ejemplo ConsultarInstalacionesAsync).
    /// </summary>
    [ApiController]
    [Route("api/instalaciones")]
    [Produces("application/json")]
    public class InstalacionesController : ControllerBase
    {
        private readonly AlmacenDatos almacen;

        public InstalacionesController(AlmacenDatos almacen)
        {
            this.almacen = almacen;
        }

        /// <summary>Lista todas las instalaciones.</summary>
        [HttpGet(Name = "ConsultarInstalaciones")]
        [ProducesResponseType(typeof(List<Instalacion>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<Instalacion>>> Get()
        {
            return Ok(await almacen.ObtenerInstalacionesAsync());
        }

        /// <summary>Devuelve una instalación por su Id.</summary>
        [HttpGet("{id:int}", Name = "ConsultarInstalacion")]
        [ProducesResponseType(typeof(Instalacion), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Instalacion>> GetPorId(int id)
        {
            Instalacion? instalacion = await almacen.ObtenerInstalacionAsync(id);
            return instalacion is null
                ? Problem(detail: "La instalación no existe.", statusCode: StatusCodes.Status404NotFound)
                : Ok(instalacion);
        }

        /// <summary>Crea una instalación nueva.</summary>
        [HttpPost(Name = "CrearInstalacion")]
        [ProducesResponseType(typeof(Instalacion), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Instalacion>> Post(Instalacion instalacion)
        {
            try
            {
                Instalacion nueva = await almacen.CrearInstalacionAsync(instalacion);
                return CreatedAtAction(nameof(GetPorId), new { id = nueva.Id }, nueva);
            }
            catch (ArgumentException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
        }

        /// <summary>Modifica una instalación existente.</summary>
        [HttpPut("{id:int}", Name = "ModificarInstalacion")]
        [ProducesResponseType(typeof(Instalacion), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Instalacion>> Put(int id, Instalacion instalacion)
        {
            try
            {
                return Ok(await almacen.ModificarInstalacionAsync(id, instalacion));
            }
            catch (ArgumentException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (KeyNotFoundException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
            }
        }

        /// <summary>Elimina una instalación (solo si no tiene reservas).</summary>
        [HttpDelete("{id:int}", Name = "EliminarInstalacion")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await almacen.EliminarInstalacionAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
            }
            catch (InvalidOperationException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
            }
        }
    }
}
