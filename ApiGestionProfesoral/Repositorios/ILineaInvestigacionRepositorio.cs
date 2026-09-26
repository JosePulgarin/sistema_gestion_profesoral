using ApiGestionProfesoral.Modelos;

namespace ApiGestionProfesoral.Repositorios;

public interface ILineaInvestigacionRepositorio
{
    Task<List<LineaInvestigacion>> ObtenerTodosAsync(int limite);
    Task<LineaInvestigacion?> ObtenerPorIdAsync(int id);
    Task<int> CrearAsync(LineaInvestigacion linea);
    Task<int> ActualizarAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}