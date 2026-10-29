using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IInteresesFuturosServicio
{
    Task<List<InteresesFuturos>> ObtenerTodosAsync();

    Task<InteresesFuturos> ObtenerPorClaveAsync(int docente, string terminoClave);

    Task CrearAsync(InteresesFuturosCrear peticion);

    Task EliminarLogicoAsync(int docente, string terminoClave);
}
