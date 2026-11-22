namespace ApiGestionProfesoral.Peticiones.Analitica;

public class AlineacionInteresesInvestigacionDto
{
    public string LineaInvestigacion { get; set; } = string.Empty;
    public string Termino { get; set; } = string.Empty;
    public int DocentesInteresados { get; set; }
}
