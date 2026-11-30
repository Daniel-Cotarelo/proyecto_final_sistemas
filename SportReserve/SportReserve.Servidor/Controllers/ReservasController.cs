using Microsoft.AspNetCore.Mvc;
using SportReserve.Servidor.Models;
using SportReserve.Servidor.Datos;

namespace SportReserve.Servidor.Controllers
{
    [ApiController]
    [Route("api/reservas")]
    public class ReservasController : ControllerBase
    {
        private readonly AlmacenDatos almacen;

        public ReservasController(AlmacenDatos almacen)
        {
            this.almacen = almacen;
        }

        [HttpGet(Name = "ConsultarReservas")]
        public ActionResult<List<Reserva>> Get(
            string? usuario = null)
        {
            List<Reserva> reservas =
                almacen.ObtenerReservas();

            if (!string.IsNullOrWhiteSpace(usuario))
            {
                reservas = reservas.FindAll(r =>
                    string.Equals(r.Usuario, usuario,
                        StringComparison.OrdinalIgnoreCase));
            }

            return Ok(reservas);
        }

        [HttpGet("{id:int}", Name = "ConsultarReserva")]
        public ActionResult<Reserva> GetPorId(int id)
        {
            Reserva? reserva = almacen.ObtenerReservas()
                .Find(r => r.Id == id);

            if (reserva == null)
            {
                return NotFound();
            }

            return Ok(reserva);
        }

        [HttpGet("disponibilidad",
            Name = "ConsultarDisponibilidad")]
        [ProducesResponseType(404)]
        public ActionResult<List<Franja>> Disponibilidad(
            int instalacionId, DateOnly fecha,
            int? excluirReserva = null)
        {
            try
            {
                return Ok(almacen.ObtenerDisponibilidad(
                    instalacionId, fecha, excluirReserva));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost(Name = "CrearReserva")]
        [ProducesResponseType(typeof(Reserva), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public ActionResult<Reserva> Post(Reserva reserva)
        {
            try
            {
                Reserva nueva = almacen.CrearReserva(reserva);

                return CreatedAtAction(
                    nameof(GetPorId),
                    new { id = nueva.Id },
                    nueva);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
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

        [HttpPut("{id:int}", Name = "ModificarReserva")]
        [ProducesResponseType(typeof(Reserva), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public ActionResult<Reserva> Put(int id, Reserva reserva)
        {
            try
            {
                return Ok(almacen.ModificarReserva(id, reserva));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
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

        [HttpDelete("{id:int}", Name = "EliminarReserva")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public IActionResult Delete(int id)
        {
            try
            {
                almacen.EliminarReserva(id);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}