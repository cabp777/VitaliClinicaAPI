using MySql.Data.MySqlClient;
using VitaliClinicaAPI.Modelo;

namespace VitaliClinicaAPI.Data
{
    public class PacienteQuery
    {
        private readonly ConexionMySql _conexion = new ConexionMySql();

        public List<Paciente> ObtenerTodos()
        {
            var lista = new List<Paciente>();
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = "SELECT * FROM pacientes";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(MapearPaciente(reader));
            }
            return lista;
        }

        public Paciente? BuscarPorCedula(string cedula)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = "SELECT * FROM pacientes WHERE cedula = @cedula LIMIT 1";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cedula", cedula);
            using var reader = cmd.ExecuteReader();

            return reader.Read() ? MapearPaciente(reader) : null;
        }

        public Paciente? BuscarPorId(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = "SELECT * FROM pacientes WHERE id = @id LIMIT 1";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();

            return reader.Read() ? MapearPaciente(reader) : null;
        }

        public Paciente CrearPaciente(Paciente nuevo)
        {
            if (string.IsNullOrWhiteSpace(nuevo.fecha_registro))
                nuevo.fecha_registro = DateTime.Now.ToString("yyyy-MM-dd");

            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = @"INSERT INTO pacientes 
                (nombre, cedula, fecha_nacimiento, genero, direccion, telefono, correo, estado_clinico, fecha_registro) 
                VALUES (@nombre, @cedula, @fecha_nacimiento, @genero, @direccion, @telefono, @correo, @estado_clinico, @fecha_registro);
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nombre", nuevo.nombre);
            cmd.Parameters.AddWithValue("@cedula", nuevo.cedula);
            cmd.Parameters.AddWithValue("@fecha_nacimiento", (object?)nuevo.fecha_nacimiento ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@genero", (object?)nuevo.genero ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@direccion", (object?)nuevo.direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@telefono", (object?)nuevo.telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@correo", (object?)nuevo.correo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@estado_clinico", (object?)nuevo.estado_clinico ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@fecha_registro", nuevo.fecha_registro);

            nuevo.id = Convert.ToInt32(cmd.ExecuteScalar());
            return nuevo;
        }

        public bool ActualizarPaciente(int id, Paciente datos)
        {
            var existente = BuscarPorId(id);
            if (existente == null) return false;

            if (!string.IsNullOrWhiteSpace(datos.nombre)) existente.nombre = datos.nombre;
            if (!string.IsNullOrWhiteSpace(datos.cedula)) existente.cedula = datos.cedula;
            if (!string.IsNullOrWhiteSpace(datos.fecha_nacimiento)) existente.fecha_nacimiento = datos.fecha_nacimiento;
            if (!string.IsNullOrWhiteSpace(datos.genero)) existente.genero = datos.genero;
            if (!string.IsNullOrWhiteSpace(datos.direccion)) existente.direccion = datos.direccion;
            if (!string.IsNullOrWhiteSpace(datos.telefono)) existente.telefono = datos.telefono;
            if (!string.IsNullOrWhiteSpace(datos.correo)) existente.correo = datos.correo;
            if (!string.IsNullOrWhiteSpace(datos.estado_clinico)) existente.estado_clinico = datos.estado_clinico;
            if (!string.IsNullOrWhiteSpace(datos.fecha_registro)) existente.fecha_registro = datos.fecha_registro;

            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = @"UPDATE pacientes SET 
                nombre = @nombre, cedula = @cedula, fecha_nacimiento = @fecha_nacimiento, 
                genero = @genero, direccion = @direccion, telefono = @telefono, 
                correo = @correo, estado_clinico = @estado_clinico, fecha_registro = @fecha_registro 
                WHERE id = @id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nombre", existente.nombre);
            cmd.Parameters.AddWithValue("@cedula", existente.cedula);
            cmd.Parameters.AddWithValue("@fecha_nacimiento", (object?)existente.fecha_nacimiento ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@genero", (object?)existente.genero ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@direccion", (object?)existente.direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@telefono", (object?)existente.telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@correo", (object?)existente.correo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@estado_clinico", (object?)existente.estado_clinico ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@fecha_registro", (object?)existente.fecha_registro ?? DBNull.Value);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool EliminarPaciente(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = "DELETE FROM pacientes WHERE id = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            return cmd.ExecuteNonQuery() > 0;
        }

        private Paciente MapearPaciente(MySqlDataReader reader)
        {
            return new Paciente
            {
                id = reader.GetInt32("id"),
                nombre = reader["nombre"]?.ToString(),
                cedula = reader["cedula"]?.ToString(),
                fecha_nacimiento = reader["fecha_nacimiento"]?.ToString(),
                genero = reader["genero"]?.ToString(),
                direccion = reader["direccion"]?.ToString(),
                telefono = reader["telefono"]?.ToString(),
                correo = reader["correo"]?.ToString(),
                estado_clinico = reader["estado_clinico"]?.ToString(),
                fecha_registro = reader["fecha_registro"]?.ToString()
            };
        }
    }
}