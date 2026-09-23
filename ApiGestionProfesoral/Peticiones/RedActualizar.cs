using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class RedActualizar
{
    [StringLength(45, ErrorMessage = "El nombre no puede superar 45 caracteres.")]
    public string? Nombre { get; set; }

    [StringLength(45, ErrorMessage = "La url no puede superar 45 caracteres.")]
    public string? Url { get; set; }

    [StringLength(45, ErrorMessage = "El país no puede superar 45 caracteres.")]
    public string? Pais { get; set; }
}