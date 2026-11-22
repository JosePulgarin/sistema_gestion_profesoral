namespace ApiGestionProfesoral.Peticiones.Analitica;

public class BecariosLineaInvestigacionDto
{
    public string LineaInvestigacion { get; set; } = string.Empty;
    public string CategoriaMinciencias { get; set; } = string.Empty;
    public int TotalBecarios { get; set; }
}
