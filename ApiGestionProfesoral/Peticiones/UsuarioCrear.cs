using System.ComponentModel.DataAnnotations;

namespace ApiGestionProfesoral.Peticiones;

public class UsuarioCrear
{
    [Required(ErrorMessage = "El campo username es obligatorio.")]
    [StringLength(100, ErrorMessage = "El username no puede superar 100 caracteres.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "El campo password es obligatorio.")]
    [StringLength(72, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 72 caracteres.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "El campo email es obligatorio.")]
    [StringLength(150, ErrorMessage = "El email no puede superar 150 caracteres.")]
    [EmailAddress(ErrorMessage = "El formato de email no es válido.")]
    public string Email { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "El nombre completo no puede superar 200 caracteres.")]
    public string? NombreCompleto { get; set; }

    public int? RolId { get; set; }
}
