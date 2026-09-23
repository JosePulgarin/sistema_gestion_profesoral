using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IAreaConocimientoServicio
{
    Task<List<AreaConocimiento>> ObtenerTodosAsync();

    Task<AreaConocimiento> ObtenerPorIdAsync(string id);

    Task CrearAsync(AreaConocimientoCrear peticion);

    Task ReemplazarAsync(
        string id,
        AreaConocimientoReemplazo peticion);

    Task ActualizarAsync(
        string id,
        AreaConocimientoActualizar peticion);

    Task EliminarLogicoAsync(string id);
}