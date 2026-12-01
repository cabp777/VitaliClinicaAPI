using System.Text.Json;
using VitaliClinicaAPI.Modelo;

namespace VitaliClinicaAPI.Data
{
    public class PacienteQuery
    {
        private List<Paciente> pacientes;
        private readonly string RutaBase = Path.Combine(Directory.GetCurrentDirectory(), "Archivos");
        private readonly string ArchivoPacientes;

        public PacienteQuery()
        {
            ArchivoPacientes = Path.Combine(RutaBase, "pacientes.json");
            pacientes = new List<Paciente>();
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
            if (File.Exists(ArchivoPacientes))
            {
                string json = File.ReadAllText(ArchivoPacientes);
                pacientes = JsonSerializer.Deserialize<List<Paciente>>(json) ?? new List<Paciente>();
            }
            else
            {
                GuardarDatos();
            }
        }

        private void GuardarDatos()
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(pacientes, opciones);
            File.WriteAllText(ArchivoPacientes, json);
        }

        public List<Paciente> ObtenerTodos()
        {
            return pacientes;
        }

        public Paciente? BuscarPorCedula(string cedula)
        {
            return pacientes.FirstOrDefault(p => p.cedula == cedula);
        }

        public Paciente? BuscarPorId(int id)
        {
            return pacientes.FirstOrDefault(p => p.id == id);
        }

        public Paciente CrearPaciente(Paciente nuevo)
        {
            nuevo.id = pacientes.Count > 0 ? pacientes.Max(p => p.id) + 1 : 1;
            if (string.IsNullOrWhiteSpace(nuevo.fecha_registro))
            {
                nuevo.fecha_registro = DateTime.Now.ToString("yyyy-MM-dd");
            }
            pacientes.Add(nuevo);
            GuardarDatos();
            return nuevo;
        }

        public bool ActualizarPaciente(int id, Paciente datos)
        {
            var existente = pacientes.FirstOrDefault(p => p.id == id);
            if (existente == null) return false;

            if (!string.IsNullOrWhiteSpace(datos.nombre))
                existente.nombre = datos.nombre;

            if (!string.IsNullOrWhiteSpace(datos.cedula))
                existente.cedula = datos.cedula;

            if (!string.IsNullOrWhiteSpace(datos.fecha_nacimiento))
                existente.fecha_nacimiento = datos.fecha_nacimiento;

            if (!string.IsNullOrWhiteSpace(datos.genero))
                existente.genero = datos.genero;

            if (!string.IsNullOrWhiteSpace(datos.direccion))
                existente.direccion = datos.direccion;

            if (!string.IsNullOrWhiteSpace(datos.telefono))
                existente.telefono = datos.telefono;

            if (!string.IsNullOrWhiteSpace(datos.correo))
                existente.correo = datos.correo;

            if (!string.IsNullOrWhiteSpace(datos.estado_clinico))
                existente.estado_clinico = datos.estado_clinico;

            if (!string.IsNullOrWhiteSpace(datos.fecha_registro))
                existente.fecha_registro = datos.fecha_registro;

            GuardarDatos();
            return true;
        }

        public bool EliminarPaciente(int id)
        {
            var existente = pacientes.FirstOrDefault(p => p.id == id);
            if (existente == null) return false;

            pacientes.Remove(existente);
            GuardarDatos();
            return true;
        }
    }
}