using ApiGestionProfesoral.Modelos;

namespace ApiGestionProfesoral.Servicios;

public interface ILineaInvestigacionServicio
{
    Task<List<LineaInvestigacion>> ListarAsync(int limite);
    Task<LineaInvestigacion> ObtenerAsync(int id);
    Task<int> CrearAsync(LineaInvestigacion linea);
    Task<int> ActualizarAsync(int id, Dictionary<string, object> datos);
    Task<int> EliminarAsync(int id);
}