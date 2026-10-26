using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IDocenteServicio
{
    Task<List<Docente>> ObtenerTodosAsync();

    Task<Docente> ObtenerPorCedulaAsync(int cedula);

    Task CrearAsync(DocenteCrear peticion);

    Task ReemplazarAsync(int cedula, DocenteReemplazo peticion);

    Task ActualizarAsync(int cedula, DocenteActualizar peticion);

    Task EliminarLogicoAsync(int cedula);
}
