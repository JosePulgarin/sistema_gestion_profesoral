using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class DocenteCrear
{
    [Required(ErrorMessage = "La cédula es obligatoria.")]
    public int? Cedula { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(60, ErrorMessage = "El nombre no puede superar 60 caracteres.")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(60, ErrorMessage = "Los apellidos no pueden superar 60 caracteres.")]
    public string Apellidos { get; set; } = string.Empty;

    [Required(ErrorMessage = "El género es obligatorio.")]
    [StringLength(12, ErrorMessage = "El género no puede superar 12 caracteres.")]
    public string Genero { get; set; } = string.Empty;

    [Required(ErrorMessage = "El cargo es obligatorio.")]
    [StringLength(30, ErrorMessage = "El cargo no puede superar 30 caracteres.")]
    public string Cargo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha de nacimiento debe tener el formato AAAA-MM-DD.")]
    public string FechaNacimiento { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [StringLength(70, ErrorMessage = "El correo no puede superar 70 caracteres.")]
    [EmailAddress(ErrorMessage = "El formato de correo no es válido.")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "La URL de CvLAC es obligatoria.")]
    [StringLength(128, ErrorMessage = "La URL de CvLAC no puede superar 128 caracteres.")]
    public string UrlCvlac { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de actualización es obligatoria.")]
    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha de actualización debe tener el formato AAAA-MM-DD.")]
    public string FechaActualizacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El escalafón es obligatorio.")]
    [StringLength(45, ErrorMessage = "El escalafón no puede superar 45 caracteres.")]
    public string Escalafon { get; set; } = string.Empty;

    [Required(ErrorMessage = "El perfil es obligatorio.")]
    public string Perfil { get; set; } = string.Empty;

    [StringLength(45, ErrorMessage = "La categoría MinCiencias no puede superar 45 caracteres.")]
    public string? CatMinciencia { get; set; }

    [Required(ErrorMessage = "La convocatoria MinCiencias es obligatoria.")]
    [StringLength(45, ErrorMessage = "La convocatoria MinCiencias no puede superar 45 caracteres.")]
    public string ConvMinciencia { get; set; } = string.Empty;

    [Required(ErrorMessage = "La nacionalidad es obligatoria.")]
    [StringLength(45, ErrorMessage = "La nacionalidad no puede superar 45 caracteres.")]
    public string Nacionalidaad { get; set; } = string.Empty;

    public int? LineaInvestigacionPrincipal { get; set; }
}
