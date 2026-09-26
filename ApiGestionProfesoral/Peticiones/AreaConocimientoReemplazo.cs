using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class AreaConocimientoReemplazo
{
    [Required(ErrorMessage = "La gran área es obligatoria.")]
    [StringLength(60, ErrorMessage = "La gran área no puede superar 60 caracteres.")]
    public string GranArea { get; set; } = string.Empty;

    [Required(ErrorMessage = "El área es obligatoria.")]
    [StringLength(60, ErrorMessage = "El área no puede superar 60 caracteres.")]
    public string Area { get; set; } = string.Empty;

    [Required(ErrorMessage = "La disciplina es obligatoria.")]
    [StringLength(200, ErrorMessage = "La disciplina no puede superar 200 caracteres.")]
    public string Disciplina { get; set; } = string.Empty;
}