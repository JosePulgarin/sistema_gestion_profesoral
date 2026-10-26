using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IEvaluacionDocenteRepositorio
{
    Task<List<EvaluacionDocente>> ObtenerTodosAsync();

    Task<EvaluacionDocente?> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(EvaluacionDocenteCrear peticion);

    Task<bool> ReemplazarAsync(int id, EvaluacionDocenteReemplazo peticion);

    Task<bool> ActualizarAsync(int id, EvaluacionDocenteActualizar peticion);

    Task<bool> EliminarLogicoAsync(int id);
}
