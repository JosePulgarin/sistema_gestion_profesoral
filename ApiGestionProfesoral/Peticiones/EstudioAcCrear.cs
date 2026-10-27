using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class EstudioAcCrear
{
    [Required(ErrorMessage = "El id del estudio es obligatorio.")]
    public int? Estudio { get; set; }

    [Required(ErrorMessage = "El área de conocimiento es obligatoria.")]
    [StringLength(10, ErrorMessage = "El área de conocimiento no puede superar 10 caracteres.")]
    public string AreaConocimiento { get; set; } = string.Empty;
}
