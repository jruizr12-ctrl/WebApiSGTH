namespace SGTH.Models
{
    public class Paciente
    {
        public string IdPaciente { get; set; } = string.Empty;
        public int NivelGravedad { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string MedicoResponsable { get; set; } = string.Empty;
    }
}