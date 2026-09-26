using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class ProgramaCrear
{
    [Required(ErrorMessage = "El id es obligatorio.")]
    public int? Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [StringLength(45, ErrorMessage = "El tipo no puede superar 45 caracteres.")]
    public string Tipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nivel es obligatorio.")]
    [StringLength(45, ErrorMessage = "El nivel no puede superar 45 caracteres.")]
    public string Nivel { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de creación es obligatoria.")]
    [StringLength(45, ErrorMessage = "La fecha de creación no puede superar 45 caracteres.")]
    public string FechaCreacion { get; set; } = string.Empty;

    [StringLength(45, ErrorMessage = "La fecha de cierre no puede superar 45 caracteres.")]
    public string? FechaCierre { get; set; }

    [Required(ErrorMessage = "El número de cohortes es obligatorio.")]
    [StringLength(45, ErrorMessage = "El número de cohortes no puede superar 45 caracteres.")]
    public string NumeroCohortes { get; set; } = string.Empty;

    [Required(ErrorMessage = "La cantidad de graduados es obligatoria.")]
    [StringLength(45, ErrorMessage = "La cantidad de graduados no puede superar 45 caracteres.")]
    public string CantGraduados { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de actualización es obligatoria.")]
    [StringLength(45, ErrorMessage = "La fecha de actualización no puede superar 45 caracteres.")]
    public string FechaActualizacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ciudad es obligatoria.")]
    [StringLength(45, ErrorMessage = "La ciudad no puede superar 45 caracteres.")]
    public string Ciudad { get; set; } = string.Empty;

    [Required(ErrorMessage = "La facultad es obligatoria.")]
    public int? Facultad { get; set; }
}