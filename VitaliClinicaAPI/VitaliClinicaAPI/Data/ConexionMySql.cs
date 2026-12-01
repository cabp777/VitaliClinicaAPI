using MySql.Data.MySqlClient;

namespace VitaliClinicaAPI.Data
{
    public class ConexionMySql
    {
        private readonly string _cadenaConexion;

        public ConexionMySql()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            _cadenaConexion = config.GetConnectionString("MySqlConnection") ?? "";
        }

        public MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(_cadenaConexion);
        }
    }
}