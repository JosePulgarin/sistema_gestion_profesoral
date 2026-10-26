namespace ApiGestionProfesoral.Modelos;

public class Experiecia
{
    public int Id { get; set; }

    public string NombreCargo { get; set; } = string.Empty;

    public string Institucion { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string FechaInicio { get; set; } = string.Empty;

    public string? FechaFin { get; set; }

    public int Docente { get; set; }

    public bool Activo { get; set; }
}
