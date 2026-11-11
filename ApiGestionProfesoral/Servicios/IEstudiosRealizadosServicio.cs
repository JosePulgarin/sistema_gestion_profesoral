using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IEstudiosRealizadosServicio
{
    Task<List<EstudiosRealizados>> ObtenerTodosAsync();

    Task<EstudiosRealizados> ObtenerPorIdAsync(int id);

    Task CrearAsync(EstudiosRealizadosCrear peticion);

    Task ReemplazarAsync(int id, EstudiosRealizadosReemplazo peticion);

    Task ActualizarAsync(int id, EstudiosRealizadosActualizar peticion);

    Task EliminarLogicoAsync(int id);
}
