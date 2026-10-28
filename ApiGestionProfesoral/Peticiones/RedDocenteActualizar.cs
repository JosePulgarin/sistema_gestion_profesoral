using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class RedDocenteActualizar
{
    public DateOnly? FechaInicio { get; set; }

    [StringLength(45, ErrorMessage = "La fecha de fin no puede superar 45 caracteres.")]
    public string? FechaFin { get; set; }

    public string? ActDestacadas { get; set; }
}
