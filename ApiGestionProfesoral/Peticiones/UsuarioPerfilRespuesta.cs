namespace ApiGestionProfesoral.Peticiones;

public class UsuarioPerfilRespuesta
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? NombreCompleto { get; set; }

    public List<string> Roles { get; set; } = new();
}
