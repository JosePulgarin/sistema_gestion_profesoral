using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;

namespace ApiGestionProfesoral.Servicios;

public class ServicioExperiecia : IExperieciaServicio
{
    private readonly IExperieciaRepositorio _repositorio;
    private readonly IDocenteRepositorio _docenteRepositorio;

    public ServicioExperiecia(
        IExperieciaRepositorio repositorio,
        IDocenteRepositorio docenteRepositorio)
    {
        _repositorio = repositorio;
        _docenteRepositorio = docenteRepositorio;
    }

    public async Task<List<Experiecia>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<Experiecia> ObtenerPorIdAsync(int id)
    {
        var experiecia = await _repositorio.ObtenerPorIdAsync(id);

        if (experiecia is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una experiencia activa con id {id}.");
        }

        return experiecia;
    }

    public async Task<int> CrearAsync(ExperieciaCrear peticion)
    {
        var doc = await _docenteRepositorio.ObtenerPorCedulaAsync(peticion.Docente!.Value);
        if (doc is null)
        {
            throw new ArgumentException(
                $"El docente con cédula {peticion.Docente.Value} no existe o no está activo.");
        }

        return await _repositorio.CrearAsync(peticion);
    }

    public async Task ReemplazarAsync(int id, ExperieciaReemplazo peticion)
    {
        var doc = await _docenteRepositorio.ObtenerPorCedulaAsync(peticion.Docente!.Value);
        if (doc is null)
        {
            throw new ArgumentException(
                $"El docente con cédula {peticion.Docente.Value} no existe o no está activo.");
        }

        var actualizado = await _repositorio.ReemplazarAsync(id, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una experiencia activa con id {id}.");
        }
    }

    public async Task ActualizarAsync(int id, ExperieciaActualizar peticion)
    {
        if (peticion.NombreCargo is null
            && peticion.Institucion is null
            && peticion.Tipo is null
            && peticion.FechaInicio is null
            && peticion.FechaFin is null
            && !peticion.Docente.HasValue)
        {
            throw new ArgumentException("PATCH debe incluir al menos un campo.");
        }

        if (peticion.Docente.HasValue)
        {
            var doc = await _docenteRepositorio.ObtenerPorCedulaAsync(peticion.Docente.Value);
            if (doc is null)
            {
                throw new ArgumentException(
                    $"El docente con cédula {peticion.Docente.Value} no existe o no está activo.");
            }
        }

        var actualizado = await _repositorio.ActualizarAsync(id, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una experiencia activa con id {id}.");
        }
    }

    public async Task EliminarLogicoAsync(int id)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(id);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una experiencia activa con id {id}.");
        }
    }
}
