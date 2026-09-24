using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class AreaConocimientoActualizar
{
    [StringLength(60, ErrorMessage = "La gran área no puede superar 60 caracteres.")]
    public string? GranArea { get; set; }

    [StringLength(60, ErrorMessage = "El área no puede superar 60 caracteres.")]
    public string? Area { get; set; }

    [StringLength(200, ErrorMessage = "La disciplina no puede superar 200 caracteres.")]
    public string? Disciplina { get; set; }
}