using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IDocenteDepartamentoRepositorio
{
    Task<List<DocenteDepartamento>> ObtenerTodosAsync();

    Task<DocenteDepartamento?> ObtenerPorClaveAsync(int docente, int departamento);

    Task CrearAsync(DocenteDepartamentoCrear peticion);

    Task<bool> ActualizarAsync(int docente, int departamento, DocenteDepartamentoActualizar peticion);

    Task<bool> EliminarLogicoAsync(int docente, int departamento);
}
