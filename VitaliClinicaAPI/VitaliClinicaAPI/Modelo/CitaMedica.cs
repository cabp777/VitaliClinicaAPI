namespace VitaliClinicaAPI.Modelo
{
    public class CitaMedica
    {
        public int id { get; set; }
        public int id_paciente { get; set; }
        public int id_medico { get; set; }
        public string? fecha { get; set; }
        public string? hora { get; set; }
        public string? especialidad { get; set; }
        public string? estado { get; set; }
    }
}