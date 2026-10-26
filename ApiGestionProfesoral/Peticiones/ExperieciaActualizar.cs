using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class ExperieciaActualizar
{
    [StringLength(45, ErrorMessage = "El nombre del cargo no puede superar 45 caracteres.")]
    public string? NombreCargo { get; set; }

    [StringLength(45, ErrorMessage = "La institución no puede superar 45 caracteres.")]
    public string? Institucion { get; set; }

    [StringLength(45, ErrorMessage = "El tipo no puede superar 45 caracteres.")]
    public string? Tipo { get; set; }

    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha de inicio debe tener el formato AAAA-MM-DD.")]
    public string? FechaInicio { get; set; }

    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha de fin debe tener el formato AAAA-MM-DD.")]
    public string? FechaFin { get; set; }

    public int? Docente { get; set; }
}
