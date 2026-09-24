using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface ITerminoClaveRepositorio
{
    Task<List<TerminoClave>> ObtenerTodosAsync();

    Task<TerminoClave?> ObtenerPorTerminoAsync(string termino);

    Task<bool> CrearAsync(TerminoClaveCrear peticion);

    Task<bool> ReemplazarAsync(
        string termino,
        TerminoClaveReemplazo peticion);

    Task<bool> ActualizarAsync(
        string termino,
        TerminoClaveActualizar peticion);

    Task<bool> EliminarLogicoAsync(string termino);
}