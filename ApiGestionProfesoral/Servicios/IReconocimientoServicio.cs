using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IReconocimientoServicio
{
    Task<List<Reconocimiento>> ObtenerTodosAsync();

    Task<Reconocimiento> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(ReconocimientoCrear peticion);

    Task ReemplazarAsync(int id, ReconocimientoReemplazo peticion);

    Task ActualizarAsync(int id, ReconocimientoActualizar peticion);

    Task EliminarLogicoAsync(int id);
}
