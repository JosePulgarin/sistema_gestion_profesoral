using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IApoyoProfesoralRepositorio
{
    Task<List<ApoyoProfesoral>> ObtenerTodosAsync();

    Task<ApoyoProfesoral?> ObtenerPorIdAsync(int estudios);

    Task CrearAsync(ApoyoProfesoralCrear peticion);

    Task<bool> ReemplazarAsync(int estudios, ApoyoProfesoralReemplazo peticion);

    Task<bool> ActualizarAsync(int estudios, ApoyoProfesoralActualizar peticion);

    Task<bool> EliminarLogicoAsync(int estudios);
}
