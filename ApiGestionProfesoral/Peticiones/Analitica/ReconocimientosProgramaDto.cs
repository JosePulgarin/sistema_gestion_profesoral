namespace ApiGestionProfesoral.Peticiones.Analitica;

public class ReconocimientosProgramaDto
{
    public string Programa { get; set; } = string.Empty;
    public string Ambito { get; set; } = string.Empty;
    public int TotalReconocimientos { get; set; }
}
