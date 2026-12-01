using System.Text.Json;
using VitaliClinicaAPI.Modelo;

namespace VitaliClinicaAPI.Data
{
    public class CitaQuery
    {
        private List<CitaMedica> citas;
        private readonly string RutaBase = Path.Combine(Directory.GetCurrentDirectory(), "Archivos");
        private readonly string ArchivoCitas;

        public CitaQuery()
        {
            ArchivoCitas = Path.Combine(RutaBase, "citas.json");
            citas = new List<CitaMedica>();
            VerificarCarpeta();
            CargarDatos();
        }

        private void VerificarCarpeta()
        {
            if (!Directory.Exists(RutaBase))
            {
                Directory.CreateDirectory(RutaBase);
            }
        }

        private void CargarDatos()
        {
            if (File.Exists(ArchivoCitas))
            {
                string json = File.ReadAllText(ArchivoCitas);
                citas = JsonSerializer.Deserialize<List<CitaMedica>>(json) ?? new List<CitaMedica>();
            }
            else
            {
                GuardarDatos();
            }
        }

        private void GuardarDatos()
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(citas, opciones);
            File.WriteAllText(ArchivoCitas, json);
        }

        public List<CitaMedica> ObtenerTodas()
        {
            return citas;
        }

        public CitaMedica? BuscarPorId(int id)
        {
            return citas.FirstOrDefault(c => c.id == id);
        }

        public CitaMedica CrearCita(CitaMedica nueva)
        {
            nueva.id = citas.Count > 0 ? citas.Max(c => c.id) + 1 : 1;
            if (string.IsNullOrWhiteSpace(nueva.estado))
            {
                nueva.estado = "Pendiente";
            }
            citas.Add(nueva);
            GuardarDatos();
            return nueva;
        }

        public bool ActualizarCita(int id, CitaMedica datos)
        {
            var existente = citas.FirstOrDefault(c => c.id == id);
            if (existente == null) return false;

            if (datos.id_paciente > 0)
                existente.id_paciente = datos.id_paciente;

            if (datos.id_medico > 0)
                existente.id_medico = datos.id_medico;

            if (!string.IsNullOrWhiteSpace(datos.fecha))
                existente.fecha = datos.fecha;

            if (!string.IsNullOrWhiteSpace(datos.hora))
                existente.hora = datos.hora;

            if (!string.IsNullOrWhiteSpace(datos.especialidad))
                existente.especialidad = datos.especialidad;

            if (!string.IsNullOrWhiteSpace(datos.estado))
                existente.estado = datos.estado;

            GuardarDatos();
            return true;
        }

        public bool EliminarCita(int id)
        {
            var existente = citas.FirstOrDefault(c => c.id == id);
            if (existente == null) return false;

            citas.Remove(existente);
            GuardarDatos();
            return true;
        }
    }
}