using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IRepositorioUsuario
{
    Task<List<Usuario>> ObtenerTodosAsync();

    Task<Usuario?> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(UsuarioCrear peticion, string passwordHash);

    Task<bool> ReemplazarAsync(
        int id,
        UsuarioReemplazo peticion,
        string? passwordHash);

    Task<bool> ActualizarAsync(
        int id,
        UsuarioActualizar peticion,
        string? passwordHash);

    Task<bool> EliminarLogicoAsync(int id);

    Task<List<string>> ObtenerRolesAsync(int usuarioId);

    Task<bool> AsignarRolAsync(int usuarioId, int rolId);

    Task<bool> RemoverRolAsync(int usuarioId, int rolId);
}
