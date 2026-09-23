using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IProgramaRepositorio
{
    Task<List<Programa>> ObtenerTodosAsync();

    Task<Programa?> ObtenerPorIdAsync(int id);

    Task<bool> CrearAsync(ProgramaCrear peticion);

    Task<bool> ReemplazarAsync(
        int id,
        ProgramaReemplazo peticion);

    Task<bool> ActualizarAsync(
        int id,
        ProgramaActualizar peticion);

    Task<bool> EliminarLogicoAsync(int id);
}