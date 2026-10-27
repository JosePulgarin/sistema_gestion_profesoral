using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IEvaluacionDocenteServicio
{
    Task<List<EvaluacionDocente>> ObtenerTodosAsync();

    Task<EvaluacionDocente> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(EvaluacionDocenteCrear peticion);

    Task ReemplazarAsync(int id, EvaluacionDocenteReemplazo peticion);

    Task ActualizarAsync(int id, EvaluacionDocenteActualizar peticion);

    Task EliminarLogicoAsync(int id);
}
