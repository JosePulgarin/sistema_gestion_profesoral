using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface ILineaInvestigacionRepositorio
{
    Task<IReadOnlyList<LineaInvestigacion>> ObtenerTodosAsync();

    Task<LineaInvestigacion?> ObtenerPorIdAsync(int id);

    Task<int> CrearAsync(LineaInvestigacionCrear peticion);

    Task<bool> ReemplazarAsync(
        int id,
        LineaInvestigacionReemplazo peticion);

    Task<bool> ActualizarAsync(
        int id,
        LineaInvestigacionActualizar peticion);

    Task<bool> EliminarLogicoAsync(int id);
}