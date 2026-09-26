using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class LineaInvestigacionActualizar
{
<<<<<<< HEAD
    [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres.")]
    public string? Nombre { get; set; }

    [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres.")]
    public string? Descripcion { get; set; }

    public bool? Activo { get; set; }
=======
    [StringLength(45, ErrorMessage = "El nombre no puede superar 45 caracteres.")]
    public string? Nombre { get; set; }

    [StringLength(256, ErrorMessage = "La descripción no puede superar 256 caracteres.")]
    public string? Descripcion { get; set; }
>>>>>>> main
}