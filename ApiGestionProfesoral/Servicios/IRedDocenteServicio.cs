using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IRedDocenteServicio
{
    Task<List<RedDocente>> ObtenerTodosAsync();

    Task<RedDocente> ObtenerPorClaveAsync(int red, int docente);

    Task CrearAsync(RedDocenteCrear peticion);

    Task ActualizarAsync(int red, int docente, RedDocenteActualizar peticion);

    Task EliminarLogicoAsync(int red, int docente);
}
