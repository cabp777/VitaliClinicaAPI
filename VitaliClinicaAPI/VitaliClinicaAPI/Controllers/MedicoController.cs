using Microsoft.AspNetCore.Mvc;
using VitaliClinicaAPI.Autenticacion;
using VitaliClinicaAPI.Data;
using VitaliClinicaAPI.Modelo;

namespace VitaliClinicaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [BasicAuthentication]
    public class MedicoController : ControllerBase
    {
        private readonly MedicoQuery _query = new MedicoQuery();

        [HttpGet]
        public IActionResult ObtenerMedicos()
        {
            return Ok(_query.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var medico = _query.BuscarPorId(id);
            if (medico == null)
                return NotFound(new { mensaje = $"No existe médico con el ID {id}." });

            return Ok(medico);
        }

        [HttpPost]
        public IActionResult CrearMedico([FromBody] Medico medico)
        {
            if (string.IsNullOrWhiteSpace(medico.nombre) || string.IsNullOrWhiteSpace(medico.cedula_profesional))
                return BadRequest(new { mensaje = "El nombre y la cédula profesional son obligatorios." });

            var creado = _query.CrearMedico(medico);
            return CreatedAtAction(nameof(BuscarPorId), new { id = creado.id }, creado);
        }

        [HttpPut("{id}")]
        public IActionResult ActualizarMedico(int id, [FromBody] Medico medico)
        {
            bool actualizado = _query.ActualizarMedico(id, medico);
            if (!actualizado)
                return NotFound(new { mensaje = $"No se encontró médico con ID {id}." });

            return Ok(new { mensaje = "Médico actualizado exitosamente." });
        }

        [HttpDelete("{id}")]
        public IActionResult EliminarMedico(int id)
        {
            bool eliminado = _query.EliminarMedico(id);
            if (!eliminado)
                return NotFound(new { mensaje = $"No se encontró médico con ID {id}." });

            return Ok(new { mensaje = "Médico eliminado exitosamente." });
        }
    }
}