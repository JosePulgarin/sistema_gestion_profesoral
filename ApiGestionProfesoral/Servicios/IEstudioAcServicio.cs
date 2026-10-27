using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IEstudioAcServicio
{
    Task<List<EstudioAc>> ObtenerTodosAsync();

    Task<EstudioAc> ObtenerPorClaveAsync(int estudio, string areaConocimiento);

    Task CrearAsync(EstudioAcCrear peticion);

    Task EliminarLogicoAsync(int estudio, string areaConocimiento);
}
