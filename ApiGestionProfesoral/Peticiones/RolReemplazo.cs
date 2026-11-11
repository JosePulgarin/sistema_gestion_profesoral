using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class RolReemplazo
{
    [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre del rol no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }
}
