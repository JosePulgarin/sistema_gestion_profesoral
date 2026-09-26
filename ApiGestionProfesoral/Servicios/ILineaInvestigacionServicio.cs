using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface ILineaInvestigacionServicio
{
    Task<IReadOnlyList<LineaInvestigacion>> ObtenerTodosAsync();

    Task<LineaInvestigacion> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(LineaInvestigacionCrear peticion);

    Task ReemplazarAsync(
        int id,
        LineaInvestigacionReemplazo peticion);

    Task ActualizarAsync(
        int id,
        LineaInvestigacionActualizar peticion);

    Task EliminarLogicoAsync(int id);
}