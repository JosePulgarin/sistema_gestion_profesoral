using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IAreaConocimientoRepositorio
{
    Task<List<AreaConocimiento>> ObtenerTodosAsync();

    Task<AreaConocimiento?> ObtenerPorIdAsync(string id);

    Task<bool> CrearAsync(AreaConocimientoCrear peticion);

    Task<bool> ReemplazarAsync(
        string id,
        AreaConocimientoReemplazo peticion);

    Task<bool> ActualizarAsync(
        string id,
        AreaConocimientoActualizar peticion);

    Task<bool> EliminarLogicoAsync(string id);
}