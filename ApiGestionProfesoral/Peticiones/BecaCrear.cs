using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class BecaCrear
{
    [Required(ErrorMessage = "El id del estudio es obligatorio.")]
    public int? Estudios { get; set; }

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [StringLength(45, ErrorMessage = "El tipo no puede superar 45 caracteres.")]
    public string Tipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La institución es obligatoria.")]
    [StringLength(80, ErrorMessage = "La institución no puede superar 80 caracteres.")]
    public string Institucion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha debe tener el formato AAAA-MM-DD.")]
    public string FechaInicio { get; set; } = string.Empty;

    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha debe tener el formato AAAA-MM-DD.")]
    public string? FechaFin { get; set; }
}
