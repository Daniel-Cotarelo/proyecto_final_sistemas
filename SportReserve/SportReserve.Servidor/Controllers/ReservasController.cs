using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SportReserve.Servidor.Datos;
using SportReserve.Servidor.Models;

namespace SportReserve.Servidor.Controllers
{
    /// <summary>
    /// API de RESERVAS: consultar, ver disponibilidad, reservar, modificar y cancelar.
    /// Todos los métodos son async: mientras se espera a la base de datos, el hilo queda libre
    /// para atender otras peticiones.
    /// </summary>
    [ApiController]
    [Route("api/reservas")]
    [Produces("application/json")]
    public class ReservasController : ControllerBase
    {
        private readonly AlmacenDatos almacen;

        public ReservasController(AlmacenDatos almacen)
        {
            this.almacen = almacen;
        }

        /// <summary>Lista las reservas. Si se indica usuario, solo las de ese usuario.</summary>
        /// <param name="usuario">Nombre del usuario (opcional).</param>
        [HttpGet(Name = "ConsultarReservas")]
        [ProducesResponseType(typeof(List<Reserva>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<Reserva>>> Get([FromQuery] string? usuario = null)
        {
            return Ok(await almacen.ObtenerReservasAsync(usuario));
        }

        /// <summary>Devuelve una reserva por su Id.</summary>
        [HttpGet("{id:int}", Name = "ConsultarReserva")]
        [ProducesResponseType(typeof(Reserva), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Reserva>> GetPorId(int id)
        {
            Reserva? reserva = await almacen.ObtenerReservaAsync(id);
            return reserva is null
                ? Problem(detail: "La reserva no existe.", statusCode: StatusCodes.Status404NotFound)
                : Ok(reserva);
        }

        /// <summary>Horas del día (9 a 20) de una instalación y si están libres.</summary>
        /// <param name="instalacionId">Instalación a consultar.</param>
        /// <param name="fecha">Día (aaaa-mm-dd).</param>
        /// <param name="excluirReserva">Id de una reserva que no cuenta como ocupada (para modificarla).</param>
        [HttpGet("disponibilidad", Name = "ConsultarDisponibilidad")]
        [ProducesResponseType(typeof(List<Franja>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Franja>>> Disponibilidad(
            [FromQuery, Required] int instalacionId,
            [FromQuery, Required] DateOnly fecha,
            [FromQuery] int? excluirReserva = null)
        {
            try
            {
                return Ok(await almacen.ObtenerDisponibilidadAsync(instalacionId, fecha, excluirReserva));
            }
            catch (KeyNotFoundException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
            }
        }

        /// <summary>Crea una reserva. Devuelve 409 si esa hora ya está reservada.</summary>
        [HttpPost(Name = "CrearReserva")]
        [ProducesResponseType(typeof(Reserva), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Reserva>> Post(Reserva reserva)
        {
            try
            {
                Reserva nueva = await almacen.CrearReservaAsync(reserva);
                return CreatedAtAction(nameof(GetPorId), new { id = nueva.Id }, nueva);
            }
            catch (ArgumentException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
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

        /// <summary>Cambia la instalación, fecha u hora de una reserva.</summary>
        [HttpPut("{id:int}", Name = "ModificarReserva")]
        [ProducesResponseType(typeof(Reserva), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Reserva>> Put(int id, Reserva reserva)
        {
            try
            {
                return Ok(await almacen.ModificarReservaAsync(id, reserva));
            }
            catch (ArgumentException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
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

        /// <summary>Cancela (elimina) una reserva.</summary>
        [HttpDelete("{id:int}", Name = "EliminarReserva")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await almacen.EliminarReservaAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
            }
        }
    }
}
