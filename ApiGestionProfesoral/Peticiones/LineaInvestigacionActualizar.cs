using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class LineaInvestigacionActualizar
{
    [StringLength(45, ErrorMessage = "El nombre no puede superar 45 caracteres.")]
    public string? Nombre { get; set; }

    [StringLength(256, ErrorMessage = "La descripción no puede superar 256 caracteres.")]
    public string? Descripcion { get; set; }
}