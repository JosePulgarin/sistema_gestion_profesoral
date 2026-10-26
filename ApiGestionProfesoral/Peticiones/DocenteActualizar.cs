using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class DocenteActualizar
{
    [StringLength(60, ErrorMessage = "El nombre no puede superar 60 caracteres.")]
    public string? Nombres { get; set; }

    [StringLength(60, ErrorMessage = "Los apellidos no pueden superar 60 caracteres.")]
    public string? Apellidos { get; set; }

    [StringLength(12, ErrorMessage = "El género no puede superar 12 caracteres.")]
    public string? Genero { get; set; }

    [StringLength(30, ErrorMessage = "El cargo no puede superar 30 caracteres.")]
    public string? Cargo { get; set; }

    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha de nacimiento debe tener el formato AAAA-MM-DD.")]
    public string? FechaNacimiento { get; set; }

    [StringLength(70, ErrorMessage = "El correo no puede superar 70 caracteres.")]
    [EmailAddress(ErrorMessage = "El formato de correo no es válido.")]
    public string? Correo { get; set; }

    [StringLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
    public string? Telefono { get; set; }

    [StringLength(128, ErrorMessage = "La URL de CvLAC no puede superar 128 caracteres.")]
    public string? UrlCvlac { get; set; }

    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha de actualización debe tener el formato AAAA-MM-DD.")]
    public string? FechaActualizacion { get; set; }

    [StringLength(45, ErrorMessage = "El escalafón no puede superar 45 caracteres.")]
    public string? Escalafon { get; set; }

    public string? Perfil { get; set; }

    [StringLength(45, ErrorMessage = "La categoría MinCiencias no puede superar 45 caracteres.")]
    public string? CatMinciencia { get; set; }

    [StringLength(45, ErrorMessage = "La convocatoria MinCiencias no puede superar 45 caracteres.")]
    public string? ConvMinciencia { get; set; }

    [StringLength(45, ErrorMessage = "La nacionalidad no puede superar 45 caracteres.")]
    public string? Nacionalidaad { get; set; }

    public int? LineaInvestigacionPrincipal { get; set; }
}
