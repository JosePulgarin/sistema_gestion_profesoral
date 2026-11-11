using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;

namespace ApiGestionProfesoral.Servicios;

public class ServicioAuth : IServicioAuth
{
    private readonly string _cadenaConexion;
    private readonly string _jwtSecret;
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;

    public ServicioAuth(
        string cadenaConexion,
        string jwtSecret,
        string jwtIssuer,
        string jwtAudience)
    {
        _cadenaConexion = cadenaConexion;
        _jwtSecret = jwtSecret;
        _jwtIssuer = jwtIssuer;
        _jwtAudience = jwtAudience;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<LoginRespuesta?> IniciarSesionAsync(LoginPeticion peticion)
    {
        if (string.IsNullOrWhiteSpace(peticion.Username) || string.IsNullOrWhiteSpace(peticion.Password))
        {
            return null;
        }

        int usuarioId;
        string username;
        string passwordHash;
        string email;
        string? nombreCompleto;

        await using (var conexion = CrearConexion())
        {
            await conexion.OpenAsync();

            const string sqlUsuario = @"
                SELECT id, username, password, email, nombre_completo
                FROM usuario
                WHERE username = @username AND activo = 1;";

            await using (var comandoUsuario = new SqlCommand(sqlUsuario, conexion))
            {
                comandoUsuario.Parameters.Add("@username", SqlDbType.VarChar, 100).Value = peticion.Username.Trim();

                await using var lector = await comandoUsuario.ExecuteReaderAsync();
                if (!await lector.ReadAsync())
                {
                    return null;
                }

                usuarioId = lector.GetInt32(lector.GetOrdinal("id"));
                username = lector.GetString(lector.GetOrdinal("username"));
                passwordHash = lector.GetString(lector.GetOrdinal("password"));
                email = lector.GetString(lector.GetOrdinal("email"));
                nombreCompleto = lector.IsDBNull(lector.GetOrdinal("nombre_completo"))
                    ? null
                    : lector.GetString(lector.GetOrdinal("nombre_completo"));
            }

            // Verificación segura con BCrypt (coste >= 11 con sal)
            bool esPasswordValida;
            try
            {
                esPasswordValida = BCrypt.Net.BCrypt.Verify(peticion.Password, passwordHash);
            }
            catch
            {
                esPasswordValida = false;
            }

            if (!esPasswordValida)
            {
                return null;
            }

            // Consultar roles asignados al usuario
            var roles = new List<string>();
            const string sqlRoles = @"
                SELECT r.nombre
                FROM rol r
                INNER JOIN rol_usuario ru ON r.id = ru.rol_id
                WHERE ru.usuario_id = @usuarioId AND r.activo = 1;";

            await using (var comandoRoles = new SqlCommand(sqlRoles, conexion))
            {
                comandoRoles.Parameters.Add("@usuarioId", SqlDbType.Int).Value = usuarioId;

                await using var lectorRoles = await comandoRoles.ExecuteReaderAsync();
                while (await lectorRoles.ReadAsync())
                {
                    roles.Add(lectorRoles.GetString(0));
                }
            }

            // Generación de token JWT firmado
            var expiracion = DateTime.UtcNow.AddHours(8);
            var tokenString = GenerarJwtToken(usuarioId, username, email, nombreCompleto, roles, expiracion);

            return new LoginRespuesta
            {
                Token = tokenString,
                Expiracion = expiracion,
                Usuario = new UsuarioPerfilRespuesta
                {
                    Id = usuarioId,
                    Username = username,
                    Email = email,
                    NombreCompleto = nombreCompleto,
                    Roles = roles
                }
            };
        }
    }

    public UsuarioPerfilRespuesta ObtenerPerfil(ClaimsPrincipal usuarioPrincipal)
    {
        var idClaim = usuarioPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? usuarioPrincipal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
            ?? "0";

        int.TryParse(idClaim, out var id);

        var username = usuarioPrincipal.FindFirst(ClaimTypes.Name)?.Value
            ?? usuarioPrincipal.FindFirst("unique_name")?.Value
            ?? string.Empty;

        var email = usuarioPrincipal.FindFirst(ClaimTypes.Email)?.Value
            ?? usuarioPrincipal.FindFirst(JwtRegisteredClaimNames.Email)?.Value
            ?? string.Empty;

        var roles = usuarioPrincipal.FindAll(ClaimTypes.Role)
            .Concat(usuarioPrincipal.FindAll("role"))
            .Select(c => c.Value)
            .Distinct()
            .ToList();

        var nombreCompleto = usuarioPrincipal.FindFirst("nombre_completo")?.Value ?? username;

        return new UsuarioPerfilRespuesta
        {
            Id = id,
            Username = username,
            Email = email,
            NombreCompleto = nombreCompleto,
            Roles = roles
        };
    }

    private string GenerarJwtToken(int id, string username, string email, string? nombreCompleto, List<string> roles, DateTime expiracion)
    {
        var llaveSeguridad = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
        var credenciales = new SigningCredentials(llaveSeguridad, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, username),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Email, email),
            new Claim("nombre_completo", nombreCompleto ?? username)
        };

        foreach (var rol in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, rol));
            claims.Add(new Claim("role", rol));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiracion,
            Issuer = _jwtIssuer,
            Audience = _jwtAudience,
            SigningCredentials = credenciales
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(tokenDescriptor);
        return handler.WriteToken(token);
    }
}
