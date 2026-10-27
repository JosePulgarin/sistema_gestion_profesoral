using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IDocenteRepositorio
{
    Task<List<Docente>> ObtenerTodosAsync();

    Task<Docente?> ObtenerPorCedulaAsync(int cedula);

    Task<bool> CrearAsync(DocenteCrear peticion);

    Task<bool> ReemplazarAsync(int cedula, DocenteReemplazo peticion);

    Task<bool> ActualizarAsync(int cedula, DocenteActualizar peticion);

    Task<bool> EliminarLogicoAsync(int cedula);
}
