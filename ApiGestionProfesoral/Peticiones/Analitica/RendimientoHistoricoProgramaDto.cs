namespace ApiGestionProfesoral.Peticiones.Analitica;

public class RendimientoHistoricoProgramaDto
{
    public string Programa { get; set; } = string.Empty;
    public string Semestre { get; set; } = string.Empty;
    public decimal PromedioCalificacion { get; set; }
}
