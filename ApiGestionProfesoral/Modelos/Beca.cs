namespace ApiGestionProfesoral.Modelos;

public class Beca
{
    public int Estudios { get; set; }

    public string Tipo { get; set; } = string.Empty;

    public string Institucion { get; set; } = string.Empty;

    public string FechaInicio { get; set; } = string.Empty;

    public string? FechaFin { get; set; }

    public bool Activo { get; set; }
}
