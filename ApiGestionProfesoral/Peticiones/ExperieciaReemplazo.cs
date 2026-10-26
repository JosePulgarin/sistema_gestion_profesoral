using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class ExperieciaReemplazo
{
    [Required(ErrorMessage = "El nombre del cargo es obligatorio.")]
    [StringLength(45, ErrorMessage = "El nombre del cargo no puede superar 45 caracteres.")]
    public string NombreCargo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La institución es obligatoria.")]
    [StringLength(45, ErrorMessage = "La institución no puede superar 45 caracteres.")]
    public string Institucion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [StringLength(45, ErrorMessage = "El tipo no puede superar 45 caracteres.")]
    public string Tipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    public string FechaInicio { get; set; } = string.Empty;

    public string? FechaFin { get; set; }

    [Required(ErrorMessage = "El docente es obligatorio.")]
    public int? Docente { get; set; }
}
