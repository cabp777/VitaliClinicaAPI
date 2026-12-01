using MySql.Data.MySqlClient;
using VitaliClinicaAPI.Modelo;

namespace VitaliClinicaAPI.Data
{
    public class CitaQuery
    {
        private readonly ConexionMySql _conexion = new ConexionMySql();

        public List<CitaMedica> ObtenerTodas()
        {
            var lista = new List<CitaMedica>();
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = "SELECT * FROM citas_medicas";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(MapearCita(reader));
            }
            return lista;
        }

        public CitaMedica? BuscarPorId(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = "SELECT * FROM citas_medicas WHERE id = @id LIMIT 1";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();

            return reader.Read() ? MapearCita(reader) : null;
        }

        public CitaMedica CrearCita(CitaMedica nueva)
        {
            if (string.IsNullOrWhiteSpace(nueva.estado))
                nueva.estado = "Pendiente";

            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = @"INSERT INTO citas_medicas 
                (id_paciente, id_medico, fecha, hora, especialidad, estado) 
                VALUES (@id_paciente, @id_medico, @fecha, @hora, @especialidad, @estado);
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_paciente", nueva.id_paciente);
            cmd.Parameters.AddWithValue("@id_medico", nueva.id_medico);
            cmd.Parameters.AddWithValue("@fecha", (object?)nueva.fecha ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@hora", (object?)nueva.hora ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@especialidad", (object?)nueva.especialidad ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@estado", nueva.estado);

            nueva.id = Convert.ToInt32(cmd.ExecuteScalar());
            return nueva;
        }

        public bool ActualizarCita(int id, CitaMedica datos)
        {
            var existente = BuscarPorId(id);
            if (existente == null) return false;

            if (datos.id_paciente > 0) existente.id_paciente = datos.id_paciente;
            if (datos.id_medico > 0) existente.id_medico = datos.id_medico;
            if (!string.IsNullOrWhiteSpace(datos.fecha)) existente.fecha = datos.fecha;
            if (!string.IsNullOrWhiteSpace(datos.hora)) existente.hora = datos.hora;
            if (!string.IsNullOrWhiteSpace(datos.especialidad)) existente.especialidad = datos.especialidad;
            if (!string.IsNullOrWhiteSpace(datos.estado)) existente.estado = datos.estado;

            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = @"UPDATE citas_medicas SET 
                id_paciente = @id_paciente, id_medico = @id_medico, fecha = @fecha, 
                hora = @hora, especialidad = @especialidad, estado = @estado 
                WHERE id = @id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@id_paciente", existente.id_paciente);
            cmd.Parameters.AddWithValue("@id_medico", existente.id_medico);
            cmd.Parameters.AddWithValue("@fecha", (object?)existente.fecha ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@hora", (object?)existente.hora ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@especialidad", (object?)existente.especialidad ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@estado", (object?)existente.estado ?? DBNull.Value);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool EliminarCita(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            conn.Open();

            string sql = "DELETE FROM citas_medicas WHERE id = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            return cmd.ExecuteNonQuery() > 0;
        }

        private CitaMedica MapearCita(MySqlDataReader reader)
        {
            return new CitaMedica
            {
                id = reader.GetInt32("id"),
                id_paciente = reader.GetInt32("id_paciente"),
                id_medico = reader.GetInt32("id_medico"),
                fecha = reader["fecha"]?.ToString(),
                hora = reader["hora"]?.ToString(),
                especialidad = reader["especialidad"]?.ToString(),
                estado = reader["estado"]?.ToString()
            };
        }
    }
}