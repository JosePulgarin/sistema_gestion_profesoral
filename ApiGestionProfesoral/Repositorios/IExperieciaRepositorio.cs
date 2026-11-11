using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IExperieciaRepositorio
{
    Task<List<Experiecia>> ObtenerTodosAsync();

    Task<Experiecia?> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(ExperieciaCrear peticion);

    Task<bool> ReemplazarAsync(int id, ExperieciaReemplazo peticion);

    Task<bool> ActualizarAsync(int id, ExperieciaActualizar peticion);

    Task<bool> EliminarLogicoAsync(int id);
}
