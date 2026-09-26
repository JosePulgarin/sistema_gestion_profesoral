using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class TerminoClaveCrear
{
    [Required(ErrorMessage = "El término es obligatorio.")]
    [StringLength(30, ErrorMessage = "El término no puede superar 30 caracteres.")]
    public string Termino { get; set; } = string.Empty;

    [StringLength(30, ErrorMessage = "El término en inglés no puede superar 30 caracteres.")]
    public string? TerminoIngles { get; set; }
}