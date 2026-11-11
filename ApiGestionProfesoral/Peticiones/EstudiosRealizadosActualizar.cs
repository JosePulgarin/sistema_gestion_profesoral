using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class EstudiosRealizadosActualizar
{
    [StringLength(45, ErrorMessage = "El título no puede superar 45 caracteres.")]
    public string? Titulo { get; set; }

    [StringLength(50, ErrorMessage = "La universidad no puede superar 50 caracteres.")]
    public string? Universidad { get; set; }

    [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "La fecha debe tener el formato AAAA-MM-DD.")]
    public string? Fecha { get; set; }

    [StringLength(45, ErrorMessage = "El tipo no puede superar 45 caracteres.")]
    public string? Tipo { get; set; }

    [StringLength(45, ErrorMessage = "La ciudad no puede superar 45 caracteres.")]
    public string? Ciudad { get; set; }

    public int? Docente { get; set; }

    public byte? InsAcreditada { get; set; }

    [StringLength(45, ErrorMessage = "La metodología no puede superar 45 caracteres.")]
    public string? Metodologia { get; set; }

    public string? PerfilEgresado { get; set; }

    [StringLength(45, ErrorMessage = "El país no puede superar 45 caracteres.")]
    public string? Pais { get; set; }
}
