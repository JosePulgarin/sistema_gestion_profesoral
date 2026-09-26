using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface ITerminoClaveServicio
{
    Task<List<TerminoClave>> ObtenerTodosAsync();

    Task<TerminoClave> ObtenerPorTerminoAsync(string termino);

    Task CrearAsync(TerminoClaveCrear peticion);

    Task ReemplazarAsync(
        string termino,
        TerminoClaveReemplazo peticion);

    Task ActualizarAsync(
        string termino,
        TerminoClaveActualizar peticion);

    Task EliminarLogicoAsync(string termino);
}