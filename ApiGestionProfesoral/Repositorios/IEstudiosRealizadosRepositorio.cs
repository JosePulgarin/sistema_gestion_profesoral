using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IEstudiosRealizadosRepositorio
{
    Task<List<EstudiosRealizados>> ObtenerTodosAsync();

    Task<EstudiosRealizados?> ObtenerPorIdAsync(int id);

    Task CrearAsync(EstudiosRealizadosCrear peticion);

    Task<bool> ReemplazarAsync(int id, EstudiosRealizadosReemplazo peticion);

    Task<bool> ActualizarAsync(int id, EstudiosRealizadosActualizar peticion);

    Task<bool> EliminarLogicoAsync(int id);
}
