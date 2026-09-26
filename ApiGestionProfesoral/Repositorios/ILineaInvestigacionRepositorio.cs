using ApiGestionProfesoral.Modelos;
<<<<<<< HEAD
=======
using ApiGestionProfesoral.Peticiones;
>>>>>>> main

namespace ApiGestionProfesoral.Repositorios;

public interface ILineaInvestigacionRepositorio
{
<<<<<<< HEAD
    Task<List<LineaInvestigacion>> ObtenerTodosAsync(int limite);
    Task<LineaInvestigacion?> ObtenerPorIdAsync(int id);
    Task<int> CrearAsync(LineaInvestigacion linea);
    Task<int> ActualizarAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
=======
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
>>>>>>> main
}