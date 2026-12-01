using System.Text.Json;
using VitaliClinicaAPI.Modelo;

namespace VitaliClinicaAPI.Data
{
    public class MedicoQuery
    {
        private List<Medico> medicos;
        private readonly string RutaBase = Path.Combine(Directory.GetCurrentDirectory(), "Archivos");
        private readonly string ArchivoMedicos;

        public MedicoQuery()
        {
            ArchivoMedicos = Path.Combine(RutaBase, "medicos.json");
            medicos = new List<Medico>();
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
            if (File.Exists(ArchivoMedicos))
            {
                string json = File.ReadAllText(ArchivoMedicos);
                medicos = JsonSerializer.Deserialize<List<Medico>>(json) ?? new List<Medico>();
            }
            else
            {
                GuardarDatos();
            }
        }

        private void GuardarDatos()
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(medicos, opciones);
            File.WriteAllText(ArchivoMedicos, json);
        }

        public List<Medico> ObtenerTodos()
        {
            return medicos;
        }

        public Medico? BuscarPorId(int id)
        {
            return medicos.FirstOrDefault(m => m.id == id);
        }

        public Medico CrearMedico(Medico nuevo)
        {
            nuevo.id = medicos.Count > 0 ? medicos.Max(m => m.id) + 1 : 1;
            if (string.IsNullOrWhiteSpace(nuevo.estado))
            {
                nuevo.estado = "Activo";
            }
            medicos.Add(nuevo);
            GuardarDatos();
            return nuevo;
        }

        public bool ActualizarMedico(int id, Medico datos)
        {
            var existente = medicos.FirstOrDefault(m => m.id == id);
            if (existente == null) return false;

            if (!string.IsNullOrWhiteSpace(datos.nombre))
                existente.nombre = datos.nombre;

            if (!string.IsNullOrWhiteSpace(datos.cedula_profesional))
                existente.cedula_profesional = datos.cedula_profesional;

            if (!string.IsNullOrWhiteSpace(datos.especialidad))
                existente.especialidad = datos.especialidad;

            if (!string.IsNullOrWhiteSpace(datos.telefono))
                existente.telefono = datos.telefono;

            if (!string.IsNullOrWhiteSpace(datos.correo))
                existente.correo = datos.correo;

            if (!string.IsNullOrWhiteSpace(datos.horario_consulta))
                existente.horario_consulta = datos.horario_consulta;

            if (!string.IsNullOrWhiteSpace(datos.estado))
                existente.estado = datos.estado;

            GuardarDatos();
            return true;
        }

        public bool EliminarMedico(int id)
        {
            var existente = medicos.FirstOrDefault(m => m.id == id);
            if (existente == null) return false;

            medicos.Remove(existente);
            GuardarDatos();
            return true;
        }
    }
}