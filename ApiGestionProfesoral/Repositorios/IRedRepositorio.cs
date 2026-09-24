using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IRedRepositorio
{
    Task<List<Red>> ObtenerTodosAsync();

    Task<Red?> ObtenerPorIdrAsync(int idr);

    Task<bool> CrearAsync(RedCrear peticion);

    Task<bool> ReemplazarAsync(
        int idr,
        RedReemplazo peticion);

    Task<bool> ActualizarAsync(
        int idr,
        RedActualizar peticion);

    Task<bool> EliminarLogicoAsync(int idr);
}