using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IBecaRepositorio
{
    Task<List<Beca>> ObtenerTodosAsync();

    Task<Beca?> ObtenerPorIdAsync(int estudios);

    Task CrearAsync(BecaCrear peticion);

    Task<bool> ReemplazarAsync(int estudios, BecaReemplazo peticion);

    Task<bool> ActualizarAsync(int estudios, BecaActualizar peticion);

    Task<bool> EliminarLogicoAsync(int estudios);
}
