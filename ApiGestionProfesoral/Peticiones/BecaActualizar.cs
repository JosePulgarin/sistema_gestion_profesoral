using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class BecaActualizar
{
    [StringLength(45, ErrorMessage = "El tipo no puede superar 45 caracteres.")]
    public string? Tipo { get; set; }

    [StringLength(80, ErrorMessage = "La institución no puede superar 80 caracteres.")]
    public string? Institucion { get; set; }

    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha debe tener el formato AAAA-MM-DD.")]
    public string? FechaInicio { get; set; }

    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha debe tener el formato AAAA-MM-DD.")]
    public string? FechaFin { get; set; }
}
