using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IApoyoProfesoralServicio
{
    Task<List<ApoyoProfesoral>> ObtenerTodosAsync();

    Task<ApoyoProfesoral> ObtenerPorIdAsync(int estudios);

    Task CrearAsync(ApoyoProfesoralCrear peticion);

    Task ReemplazarAsync(int estudios, ApoyoProfesoralReemplazo peticion);

    Task ActualizarAsync(int estudios, ApoyoProfesoralActualizar peticion);

    Task EliminarLogicoAsync(int estudios);
}
