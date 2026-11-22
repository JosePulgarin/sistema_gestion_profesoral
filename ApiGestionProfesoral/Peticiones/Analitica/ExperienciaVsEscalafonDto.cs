namespace ApiGestionProfesoral.Peticiones.Analitica;

public class ExperienciaVsEscalafonDto
{
    public string Programa { get; set; } = string.Empty;
    public string Escalafon { get; set; } = string.Empty;
    public string TipoExperiencia { get; set; } = string.Empty;
    public int RegistrosExperiencia { get; set; }
}
