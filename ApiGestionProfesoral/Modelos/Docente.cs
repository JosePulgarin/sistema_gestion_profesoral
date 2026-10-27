namespace ApiGestionProfesoral.Modelos;

public class Docente
{
    public int Cedula { get; set; }

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Genero { get; set; } = string.Empty;

    public string Cargo { get; set; } = string.Empty;

    public string FechaNacimiento { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string UrlCvlac { get; set; } = string.Empty;

    public string FechaActualizacion { get; set; } = string.Empty;

    public string Escalafon { get; set; } = string.Empty;

    public string Perfil { get; set; } = string.Empty;

    public string? CatMinciencia { get; set; }

    public string ConvMinciencia { get; set; } = string.Empty;

    public string Nacionalidaad { get; set; } = string.Empty;

    public int? LineaInvestigacionPrincipal { get; set; }

    public bool Activo { get; set; }
}
