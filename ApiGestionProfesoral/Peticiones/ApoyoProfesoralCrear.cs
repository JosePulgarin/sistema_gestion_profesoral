using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class ApoyoProfesoralCrear
{
    [Required(ErrorMessage = "El id del estudio es obligatorio.")]
    public int? Estudios { get; set; }

    [Required(ErrorMessage = "El campo con_apoyo es obligatorio.")]
    public byte? ConApoyo { get; set; }

    [Required(ErrorMessage = "La institución es obligatoria.")]
    [StringLength(45, ErrorMessage = "La institución no puede superar 45 caracteres.")]
    public string Institucion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [StringLength(45, ErrorMessage = "El tipo no puede superar 45 caracteres.")]
    public string Tipo { get; set; } = string.Empty;
}
