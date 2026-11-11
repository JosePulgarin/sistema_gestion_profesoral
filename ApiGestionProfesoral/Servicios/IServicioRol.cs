using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IServicioRol
{
    Task<List<Rol>> ObtenerTodosAsync();

    Task<Rol> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(RolCrear peticion);

    Task ReemplazarAsync(int id, RolReemplazo peticion);

    Task ActualizarAsync(int id, RolActualizar peticion);

    Task EliminarLogicoAsync(int id);
}
