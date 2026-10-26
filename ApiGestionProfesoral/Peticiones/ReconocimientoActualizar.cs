using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class ReconocimientoActualizar
{
    [StringLength(45, ErrorMessage = "El tipo no puede superar 45 caracteres.")]
    public string? Tipo { get; set; }

    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha debe tener el formato AAAA-MM-DD.")]
    public string? Fecha { get; set; }

    [StringLength(45, ErrorMessage = "La institución no puede superar 45 caracteres.")]
    public string? Institucion { get; set; }

    [StringLength(45, ErrorMessage = "El nombre no puede superar 45 caracteres.")]
    public string? Nombre { get; set; }

    [StringLength(45, ErrorMessage = "El ámbito no puede superar 45 caracteres.")]
    public string? Ambito { get; set; }

    public int? Docente { get; set; }
}
