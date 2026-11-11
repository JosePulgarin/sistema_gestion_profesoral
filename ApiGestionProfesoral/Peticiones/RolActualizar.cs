using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class RolActualizar
{
    [StringLength(100, ErrorMessage = "El nombre del rol no puede superar 100 caracteres.")]
    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public bool? Activo { get; set; }
}
