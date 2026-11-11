using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IRedDocenteRepositorio
{
    Task<List<RedDocente>> ObtenerTodosAsync();

    Task<RedDocente?> ObtenerPorClaveAsync(int red, int docente);

    Task CrearAsync(RedDocenteCrear peticion);

    Task<bool> ActualizarAsync(int red, int docente, RedDocenteActualizar peticion);

    Task<bool> EliminarLogicoAsync(int red, int docente);
}
