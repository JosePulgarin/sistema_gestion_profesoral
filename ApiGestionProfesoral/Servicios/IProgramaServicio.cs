using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IProgramaServicio
{
    Task<List<Programa>> ObtenerTodosAsync();

    Task<Programa> ObtenerPorIdAsync(int id);

    Task CrearAsync(ProgramaCrear peticion);

    Task ReemplazarAsync(
        int id,
        ProgramaReemplazo peticion);

    Task ActualizarAsync(
        int id,
        ProgramaActualizar peticion);

    Task EliminarLogicoAsync(int id);
}