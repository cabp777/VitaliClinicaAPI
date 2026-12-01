using Microsoft.AspNetCore.Mvc;
using VitaliClinicaAPI.Autenticacion;
using VitaliClinicaAPI.Data;
using VitaliClinicaAPI.Modelo;

namespace VitaliClinicaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [BasicAuthentication]
    public class PacienteController : ControllerBase
    {
        private readonly PacienteQuery _query = new PacienteQuery();

        [HttpGet]
        public IActionResult ObtenerPacientes()
        {
            return Ok(_query.ObtenerTodos());
        }

        [HttpGet("cedula/{cedula}")]
        public IActionResult BuscarPorCedula(string cedula)
        {
            var paciente = _query.BuscarPorCedula(cedula);
            if (paciente == null)
                return NotFound(new { mensaje = $"No existe paciente con la cédula {cedula}." });

            return Ok(paciente);
        }

        [HttpPost]
        public IActionResult CrearPaciente([FromBody] Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.nombre) || string.IsNullOrWhiteSpace(paciente.cedula))
                return BadRequest(new { mensaje = "El nombre y la cédula son obligatorios." });

            var creado = _query.CrearPaciente(paciente);
            return CreatedAtAction(nameof(BuscarPorCedula), new { cedula = creado.cedula }, creado);
        }

        [HttpPut("{id}")]
        public IActionResult ActualizarPaciente(int id, [FromBody] Paciente paciente)
        {
            bool actualizado = _query.ActualizarPaciente(id, paciente);
            if (!actualizado)
                return NotFound(new { mensaje = $"No se encontró paciente con ID {id}." });

            return Ok(new { mensaje = "Paciente actualizado exitosamente." });
        }

        [HttpDelete("{id}")]
        public IActionResult EliminarPaciente(int id)
        {
            bool eliminado = _query.EliminarPaciente(id);
            if (!eliminado)
                return NotFound(new { mensaje = $"No se encontró paciente con ID {id}." });

            return Ok(new { mensaje = "Paciente eliminado exitosamente." });
        }
    }
}