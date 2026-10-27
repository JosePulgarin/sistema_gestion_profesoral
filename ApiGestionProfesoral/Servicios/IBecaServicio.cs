using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IBecaServicio
{
    Task<List<Beca>> ObtenerTodosAsync();

    Task<Beca> ObtenerPorIdAsync(int estudios);

    Task CrearAsync(BecaCrear peticion);

    Task ReemplazarAsync(int estudios, BecaReemplazo peticion);

    Task ActualizarAsync(int estudios, BecaActualizar peticion);

    Task EliminarLogicoAsync(int estudios);
}
