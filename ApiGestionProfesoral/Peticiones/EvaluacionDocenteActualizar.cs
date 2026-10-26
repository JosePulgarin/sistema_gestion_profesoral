using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class EvaluacionDocenteActualizar
{
    [Range(0.0, 5.0, ErrorMessage = "La calificación debe estar entre 0.0 y 5.0.")]
    public float? Calificacion { get; set; }

    [StringLength(45, ErrorMessage = "El semestre no puede superar 45 caracteres.")]
    public string? Semestre { get; set; }

    public int? Docente { get; set; }
}
