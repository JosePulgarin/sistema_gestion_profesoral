using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class UsuarioReemplazo
{
    [Required(ErrorMessage = "El campo email es obligatorio.")]
    [StringLength(150, ErrorMessage = "El email no puede superar 150 caracteres.")]
    [EmailAddress(ErrorMessage = "El formato de email no es válido.")]
    public string Email { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "El nombre completo no puede superar 200 caracteres.")]
    public string? NombreCompleto { get; set; }

    [StringLength(72, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 72 caracteres.")]
    public string? Password { get; set; }
}
