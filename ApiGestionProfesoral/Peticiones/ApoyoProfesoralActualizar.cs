using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class ApoyoProfesoralActualizar
{
    public byte? ConApoyo { get; set; }

    [StringLength(45, ErrorMessage = "La institución no puede superar 45 caracteres.")]
    public string? Institucion { get; set; }

    [StringLength(45, ErrorMessage = "El tipo no puede superar 45 caracteres.")]
    public string? Tipo { get; set; }
}
