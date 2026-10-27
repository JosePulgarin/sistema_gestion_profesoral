using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class EstudiosRealizadosCrear
{
    [Required(ErrorMessage = "El id es obligatorio.")]
    public int? Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(45, ErrorMessage = "El título no puede superar 45 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La universidad es obligatoria.")]
    [StringLength(50, ErrorMessage = "La universidad no puede superar 50 caracteres.")]
    public string Universidad { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha debe tener el formato AAAA-MM-DD.")]
    public string Fecha { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [StringLength(45, ErrorMessage = "El tipo no puede superar 45 caracteres.")]
    public string Tipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ciudad es obligatoria.")]
    [StringLength(45, ErrorMessage = "La ciudad no puede superar 45 caracteres.")]
    public string Ciudad { get; set; } = string.Empty;

    [Required(ErrorMessage = "El docente es obligatorio.")]
    public int? Docente { get; set; }

    [Required(ErrorMessage = "La institución acreditada es obligatoria.")]
    public byte? InsAcreditada { get; set; }

    [Required(ErrorMessage = "La metodología es obligatoria.")]
    [StringLength(45, ErrorMessage = "La metodología no puede superar 45 caracteres.")]
    public string Metodologia { get; set; } = string.Empty;

    [Required(ErrorMessage = "El perfil del egresado es obligatorio.")]
    public string PerfilEgresado { get; set; } = string.Empty;

    [Required(ErrorMessage = "El país es obligatorio.")]
    [StringLength(45, ErrorMessage = "El país no puede superar 45 caracteres.")]
    public string Pais { get; set; } = string.Empty;
}
