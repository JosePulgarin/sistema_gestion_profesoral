namespace ApiGestionProfesoral.Modelos;

public class EstudiosRealizados
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Universidad { get; set; } = string.Empty;

    public string Fecha { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Ciudad { get; set; } = string.Empty;

    public int Docente { get; set; }

    public byte InsAcreditada { get; set; }

    public string Metodologia { get; set; } = string.Empty;

    public string PerfilEgresado { get; set; } = string.Empty;

    public string Pais { get; set; } = string.Empty;

    public bool Activo { get; set; }
}
