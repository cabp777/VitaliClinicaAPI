namespace VitaliClinicaAPI.Modelo
{
    public class Paciente
    {
        public int id { get; set; }
        public string? nombre { get; set; }
        public string? cedula { get; set; }
        public string? fecha_nacimiento { get; set; }
        public string? genero { get; set; }
        public string? direccion { get; set; }
        public string? telefono { get; set; }
        public string? correo { get; set; }
        public string? estado_clinico { get; set; }
        public string? fecha_registro { get; set; }
    }
}