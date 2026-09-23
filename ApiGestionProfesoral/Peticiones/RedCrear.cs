using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class RedCrear
{
    [Required(ErrorMessage = "El idr es obligatorio.")]
    public int? Idr { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(45, ErrorMessage = "El nombre no puede superar 45 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La url es obligatoria.")]
    [StringLength(45, ErrorMessage = "La url no puede superar 45 caracteres.")]
    public string Url { get; set; } = string.Empty;

    [Required(ErrorMessage = "El país es obligatorio.")]
    [StringLength(45, ErrorMessage = "El país no puede superar 45 caracteres.")]
    public string Pais { get; set; } = string.Empty;
}