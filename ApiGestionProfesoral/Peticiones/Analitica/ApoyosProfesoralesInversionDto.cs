namespace ApiGestionProfesoral.Peticiones.Analitica;

public class ApoyosProfesoralesInversionDto
{
    public string Programa { get; set; } = string.Empty;
    public string TipoApoyo { get; set; } = string.Empty;
    public int TotalBeneficiarios { get; set; }
}
