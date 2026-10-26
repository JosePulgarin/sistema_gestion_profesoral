using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IReconocimientoRepositorio
{
    Task<List<Reconocimiento>> ObtenerTodosAsync();

    Task<Reconocimiento?> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(ReconocimientoCrear peticion);

    Task<bool> ReemplazarAsync(int id, ReconocimientoReemplazo peticion);

    Task<bool> ActualizarAsync(int id, ReconocimientoActualizar peticion);

    Task<bool> EliminarLogicoAsync(int id);
}
