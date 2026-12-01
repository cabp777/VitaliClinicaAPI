namespace VitaliClinicaAPI.Modelo
{
    public class Medico
    {
        public int id { get; set; }
        public string? nombre { get; set; }
        public string? cedula_profesional { get; set; }
        public string? especialidad { get; set; }
        public string? telefono { get; set; }
        public string? correo { get; set; }
        public string? horario_consulta { get; set; }
        public string? estado { get; set; }
    }
}