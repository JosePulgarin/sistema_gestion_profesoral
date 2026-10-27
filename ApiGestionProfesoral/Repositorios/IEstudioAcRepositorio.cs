using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Repositorios;

public interface IEstudioAcRepositorio
{
    Task<List<EstudioAc>> ObtenerTodosAsync();

    Task<EstudioAc?> ObtenerPorClaveAsync(int estudio, string areaConocimiento);

    Task CrearAsync(EstudioAcCrear peticion);

    Task<bool> EliminarLogicoAsync(int estudio, string areaConocimiento);
}
