using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class ProgramaActualizar
{
    [StringLength(150, ErrorMessage = "El nombre no puede superar 150 caracteres.")]
    public string? Nombre { get; set; }

    [StringLength(45, ErrorMessage = "El tipo no puede superar 45 caracteres.")]
    public string? Tipo { get; set; }

    [StringLength(45, ErrorMessage = "El nivel no puede superar 45 caracteres.")]
    public string? Nivel { get; set; }

    [StringLength(45, ErrorMessage = "La fecha de creación no puede superar 45 caracteres.")]
    public string? FechaCreacion { get; set; }

    [StringLength(45, ErrorMessage = "La fecha de cierre no puede superar 45 caracteres.")]
    public string? FechaCierre { get; set; }

    [StringLength(45, ErrorMessage = "El número de cohortes no puede superar 45 caracteres.")]
    public string? NumeroCohortes { get; set; }

    [StringLength(45, ErrorMessage = "La cantidad de graduados no puede superar 45 caracteres.")]
    public string? CantGraduados { get; set; }

    [StringLength(45, ErrorMessage = "La fecha de actualización no puede superar 45 caracteres.")]
    public string? FechaActualizacion { get; set; }

    [StringLength(45, ErrorMessage = "La ciudad no puede superar 45 caracteres.")]
    public string? Ciudad { get; set; }

    public int? Facultad { get; set; }
}