using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class LineaInvestigacionReemplazo
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
<<<<<<< HEAD
    [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El campo activo es obligatorio.")]
    public bool Activo { get; set; }
=======
    [StringLength(45, ErrorMessage = "El nombre no puede superar 45 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(256, ErrorMessage = "La descripción no puede superar 256 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;
>>>>>>> main
}