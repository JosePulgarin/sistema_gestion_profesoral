using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IRedServicio
{
    Task<List<Red>> ObtenerTodosAsync();

    Task<Red> ObtenerPorIdrAsync(int idr);

    Task CrearAsync(RedCrear peticion);

    Task ReemplazarAsync(int idr, RedReemplazo peticion);

    Task ActualizarAsync(int idr, RedActualizar peticion);

    Task EliminarLogicoAsync(int idr);
}