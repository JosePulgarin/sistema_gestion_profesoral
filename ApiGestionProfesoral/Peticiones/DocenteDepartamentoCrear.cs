using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class DocenteDepartamentoCrear
{
    [Required(ErrorMessage = "El docente es obligatorio.")]
    public int? Docente { get; set; }

    [Required(ErrorMessage = "El departamento es obligatorio.")]
    public int? Departamento { get; set; }

    [Required(ErrorMessage = "La dedicación es obligatoria.")]
    [StringLength(15, ErrorMessage = "La dedicación no puede superar 15 caracteres.")]
    public string Dedicacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La modalidad es obligatoria.")]
    [StringLength(45, ErrorMessage = "La modalidad no puede superar 45 caracteres.")]
    public string Modalidad { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
    public DateOnly? FechaIngreso { get; set; }

    public DateOnly? FechaSalida { get; set; }
}
