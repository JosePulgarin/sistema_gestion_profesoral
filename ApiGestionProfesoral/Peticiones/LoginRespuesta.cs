namespace ApiGestionProfesoral.Peticiones;

public class LoginRespuesta
{
    public string Token { get; set; } = string.Empty;

    public DateTime Expiracion { get; set; }

    public UsuarioPerfilRespuesta Usuario { get; set; } = new();
}
