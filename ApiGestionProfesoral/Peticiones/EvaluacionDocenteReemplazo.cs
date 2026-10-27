using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class EvaluacionDocenteReemplazo
{
    [Required(ErrorMessage = "La calificación es obligatoria.")]
    [Range(0.0, 5.0, ErrorMessage = "La calificación debe estar entre 0.0 y 5.0.")]
    public float? Calificacion { get; set; }

    [Required(ErrorMessage = "El semestre es obligatorio.")]
    [StringLength(45, ErrorMessage = "El semestre no puede superar 45 caracteres.")]
    public string Semestre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El docente es obligatorio.")]
    public int? Docente { get; set; }
}
