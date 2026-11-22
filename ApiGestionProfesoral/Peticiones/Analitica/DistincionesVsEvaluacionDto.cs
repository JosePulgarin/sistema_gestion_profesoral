namespace ApiGestionProfesoral.Peticiones.Analitica;

public class DistincionesVsEvaluacionDto
{
    public string Programa { get; set; } = string.Empty;
    public string DocenteNombre { get; set; } = string.Empty;
    public decimal PromedioEvaluacion { get; set; }
    public int TotalReconocimientos { get; set; }
}
