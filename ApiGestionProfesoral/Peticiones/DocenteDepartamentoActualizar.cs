using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class DocenteDepartamentoActualizar
{
    [StringLength(15, ErrorMessage = "La dedicación no puede superar 15 caracteres.")]
    public string? Dedicacion { get; set; }

    [StringLength(45, ErrorMessage = "La modalidad no puede superar 45 caracteres.")]
    public string? Modalidad { get; set; }

    public DateOnly? FechaIngreso { get; set; }

    public DateOnly? FechaSalida { get; set; }
}
