using ApiGestionProfesoral.Modelos;
<<<<<<< HEAD
=======
using ApiGestionProfesoral.Peticiones;
>>>>>>> main

namespace ApiGestionProfesoral.Servicios;

public interface ILineaInvestigacionServicio
{
<<<<<<< HEAD
    Task<List<LineaInvestigacion>> ListarAsync(int limite);
    Task<LineaInvestigacion> ObtenerAsync(int id);
    Task<int> CrearAsync(LineaInvestigacion linea);
    Task<int> ActualizarAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
=======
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
>>>>>>> main
}