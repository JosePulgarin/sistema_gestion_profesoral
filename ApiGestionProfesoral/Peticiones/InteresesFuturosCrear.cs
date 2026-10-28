using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class InteresesFuturosCrear
{
    [Required(ErrorMessage = "El docente es obligatorio.")]
    public int? Docente { get; set; }

    [Required(ErrorMessage = "El término clave es obligatorio.")]
    [StringLength(30, ErrorMessage = "El término clave no puede superar 30 caracteres.")]
    public string TerminoClave { get; set; } = string.Empty;
}
