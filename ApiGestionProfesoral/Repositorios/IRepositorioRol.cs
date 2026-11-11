using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IRepositorioRol
{
    Task<List<Rol>> ObtenerTodosAsync();

    Task<Rol?> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(RolCrear peticion);

    Task<bool> ReemplazarAsync(int id, RolReemplazo peticion);

    Task<bool> ActualizarAsync(int id, RolActualizar peticion);

    Task<bool> EliminarLogicoAsync(int id);
}
