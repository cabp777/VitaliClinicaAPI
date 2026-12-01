using Microsoft.AspNetCore.Mvc;
using VitaliClinicaAPI.Autenticacion;
using VitaliClinicaAPI.Data;
using VitaliClinicaAPI.Modelo;

namespace VitaliClinicaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [BasicAuthentication]
    public class CitaMedicaController : ControllerBase
    {
        private readonly CitaQuery _citaQuery = new CitaQuery();
        private readonly PacienteQuery _pacienteQuery = new PacienteQuery();
        private readonly MedicoQuery _medicoQuery = new MedicoQuery();

        [HttpGet]
        public IActionResult ObtenerCitas()
        {
            return Ok(_citaQuery.ObtenerTodas());
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var cita = _citaQuery.BuscarPorId(id);
            if (cita == null)
                return NotFound(new { mensaje = $"No existe cita médica con el ID {id}." });

            return Ok(cita);
        }

        [HttpPost]
        public IActionResult CrearCita([FromBody] CitaMedica cita)
        {
            if (_pacienteQuery.BuscarPorId(cita.id_paciente) == null)
                return BadRequest(new { mensaje = $"El paciente con ID {cita.id_paciente} no está registrado." });

            if (_medicoQuery.BuscarPorId(cita.id_medico) == null)
                return BadRequest(new { mensaje = $"El médico con ID {cita.id_medico} no está registrado." });

            var creada = _citaQuery.CrearCita(cita);
            return CreatedAtAction(nameof(BuscarPorId), new { id = creada.id }, creada);
        }

        [HttpPut("{id}")]
        public IActionResult ActualizarCita(int id, [FromBody] CitaMedica cita)
        {
            bool actualizado = _citaQuery.ActualizarCita(id, cita);
            if (!actualizado)
                return NotFound(new { mensaje = $"No se encontró cita con ID {id}." });

            return Ok(new { mensaje = "Cita médica actualizada exitosamente." });
        }

        [HttpDelete("{id}")]
        public IActionResult EliminarCita(int id)
        {
            bool eliminado = _citaQuery.EliminarCita(id);
            if (!eliminado)
                return NotFound(new { mensaje = $"No se encontró cita con ID {id}." });

            return Ok(new { mensaje = "Cita médica eliminada exitosamente." });
        }
    }
}