using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class TerminoClaveReemplazo
{
    [StringLength(30, ErrorMessage = "El término en inglés no puede superar 30 caracteres.")]
    public string? TerminoIngles { get; set; }
}