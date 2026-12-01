using MySql.Data.MySqlClient;
using VitaliClinicaAPI.Modelo;

namespace VitaliClinicaAPI.Data
{
    public class MedicoQuery
    {
        private readonly ConexionMySql _conexion = new ConexionMySql();

        public List<Medico> ObtenerTodos()
        {
            var lista = new List<Medico>();
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = "SELECT * FROM medicos";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(MapearMedico(reader));
            }
            return lista;
        }

        public Medico? BuscarPorId(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = "SELECT * FROM medicos WHERE id = @id LIMIT 1";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();

            return reader.Read() ? MapearMedico(reader) : null;
        }

        public Medico CrearMedico(Medico nuevo)
        {
            if (string.IsNullOrWhiteSpace(nuevo.estado))
                nuevo.estado = "Activo";

            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = @"INSERT INTO medicos 
                (nombre, cedula_profesional, especialidad, telefono, correo, horario_consulta, estado) 
                VALUES (@nombre, @cedula_profesional, @especialidad, @telefono, @correo, @horario_consulta, @estado);
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nombre", nuevo.nombre);
            cmd.Parameters.AddWithValue("@cedula_profesional", nuevo.cedula_profesional);
            cmd.Parameters.AddWithValue("@especialidad", (object?)nuevo.especialidad ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@telefono", (object?)nuevo.telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@correo", (object?)nuevo.correo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@horario_consulta", (object?)nuevo.horario_consulta ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@estado", nuevo.estado);

            nuevo.id = Convert.ToInt32(cmd.ExecuteScalar());
            return nuevo;
        }

        public bool ActualizarMedico(int id, Medico datos)
        {
            var existente = BuscarPorId(id);
            if (existente == null) return false;

            if (!string.IsNullOrWhiteSpace(datos.nombre)) existente.nombre = datos.nombre;
            if (!string.IsNullOrWhiteSpace(datos.cedula_profesional)) existente.cedula_profesional = datos.cedula_profesional;
            if (!string.IsNullOrWhiteSpace(datos.especialidad)) existente.especialidad = datos.especialidad;
            if (!string.IsNullOrWhiteSpace(datos.telefono)) existente.telefono = datos.telefono;
            if (!string.IsNullOrWhiteSpace(datos.correo)) existente.correo = datos.correo;
            if (!string.IsNullOrWhiteSpace(datos.horario_consulta)) existente.horario_consulta = datos.horario_consulta;
            if (!string.IsNullOrWhiteSpace(datos.estado)) existente.estado = datos.estado;

            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = @"UPDATE medicos SET 
                nombre = @nombre, cedula_profesional = @cedula_profesional, especialidad = @especialidad, 
                telefono = @telefono, correo = @correo, horario_consulta = @horario_consulta, estado = @estado 
                WHERE id = @id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nombre", existente.nombre);
            cmd.Parameters.AddWithValue("@cedula_profesional", existente.cedula_profesional);
            cmd.Parameters.AddWithValue("@especialidad", (object?)existente.especialidad ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@telefono", (object?)existente.telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@correo", (object?)existente.correo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@horario_consulta", (object?)existente.horario_consulta ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@estado", (object?)existente.estado ?? DBNull.Value);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool EliminarMedico(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = "DELETE FROM medicos WHERE id = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            return cmd.ExecuteNonQuery() > 0;
        }

        private Medico MapearMedico(MySqlDataReader reader)
        {
            return new Medico
            {
                id = reader.GetInt32("id"),
                nombre = reader["nombre"]?.ToString(),
                cedula_profesional = reader["cedula_profesional"]?.ToString(),
                especialidad = reader["especialidad"]?.ToString(),
                telefono = reader["telefono"]?.ToString(),
                correo = reader["correo"]?.ToString(),
                horario_consulta = reader["horario_consulta"]?.ToString(),
                estado = reader["estado"]?.ToString()
            };
        }
    }
}