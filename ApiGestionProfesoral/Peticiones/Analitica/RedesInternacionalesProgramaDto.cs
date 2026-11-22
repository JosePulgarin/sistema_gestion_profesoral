namespace ApiGestionProfesoral.Peticiones.Analitica;

public class RedesInternacionalesProgramaDto
{
    public string Pais { get; set; } = string.Empty;
    public string Programa { get; set; } = string.Empty;
    public int TotalDocentesEnRed { get; set; }
}
