using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IDocenteDepartamentoServicio
{
    Task<List<DocenteDepartamento>> ObtenerTodosAsync();

    Task<DocenteDepartamento> ObtenerPorClaveAsync(int docente, int departamento);

    Task CrearAsync(DocenteDepartamentoCrear peticion);

    Task ActualizarAsync(int docente, int departamento, DocenteDepartamentoActualizar peticion);

    Task EliminarLogicoAsync(int docente, int departamento);
}
