using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IInteresesFuturosRepositorio
{
    Task<List<InteresesFuturos>> ObtenerTodosAsync();

    Task<InteresesFuturos?> ObtenerPorClaveAsync(int docente, string terminoClave);

    Task CrearAsync(InteresesFuturosCrear peticion);

    Task<bool> EliminarLogicoAsync(int docente, string terminoClave);
}
