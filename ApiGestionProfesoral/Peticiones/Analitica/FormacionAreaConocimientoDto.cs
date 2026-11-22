namespace ApiGestionProfesoral.Peticiones.Analitica;

public class FormacionAreaConocimientoDto
{
    public string GranArea { get; set; } = string.Empty;
    public string Disciplina { get; set; } = string.Empty;
    public int TotalDocentes { get; set; }
}
