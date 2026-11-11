using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IServicioUsuario
{
    Task<List<UsuarioRespuesta>> ObtenerTodosAsync();

    Task<UsuarioRespuesta> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(UsuarioCrear peticion);

    Task ReemplazarAsync(int id, UsuarioReemplazo peticion);

    Task ActualizarAsync(int id, UsuarioActualizar peticion);

    Task EliminarLogicoAsync(int id);

    Task<List<string>> ObtenerRolesAsync(int id);

    Task AsignarRolAsync(int id, int rolId);

    Task RemoverRolAsync(int id, int rolId);
}
