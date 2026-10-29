using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class RedDocenteCrear
{
    [Required(ErrorMessage = "La red es obligatoria.")]
    public int? Red { get; set; }

    [Required(ErrorMessage = "El docente es obligatorio.")]
    public int? Docente { get; set; }

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    public DateOnly? FechaInicio { get; set; }

    [StringLength(45, ErrorMessage = "La fecha de fin no puede superar 45 caracteres.")]
    public string? FechaFin { get; set; }

    [Required(ErrorMessage = "Las actividades destacadas son obligatorias.")]
    public string ActDestacadas { get; set; } = string.Empty;
}
