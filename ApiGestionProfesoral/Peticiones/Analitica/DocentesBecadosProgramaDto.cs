namespace ApiGestionProfesoral.Peticiones.Analitica;

public class DocentesBecadosProgramaDto
{
    public string Programa { get; set; } = string.Empty;
    public string NivelEstudio { get; set; } = string.Empty;
    public int TotalDocentesBecados { get; set; }
}
