using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IExperieciaServicio
{
    Task<List<Experiecia>> ObtenerTodosAsync();

    Task<Experiecia> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(ExperieciaCrear peticion);

    Task ReemplazarAsync(int id, ExperieciaReemplazo peticion);

    Task ActualizarAsync(int id, ExperieciaActualizar peticion);

    Task EliminarLogicoAsync(int id);
}
