using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;

namespace ApiGestionProfesoral.Servicios;

public class ServicioEvaluacionDocente : IEvaluacionDocenteServicio
{
    private readonly IEvaluacionDocenteRepositorio _repositorio;
    private readonly IDocenteRepositorio _docenteRepositorio;

    public ServicioEvaluacionDocente(
        IEvaluacionDocenteRepositorio repositorio,
        IDocenteRepositorio docenteRepositorio)
    {
        _repositorio = repositorio;
        _docenteRepositorio = docenteRepositorio;
    }

    public async Task<List<EvaluacionDocente>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<EvaluacionDocente> ObtenerPorIdAsync(int id)
    {
        var evaluacion = await _repositorio.ObtenerPorIdAsync(id);

        if (evaluacion is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una evaluación docente activa con id {id}.");
        }

        return evaluacion;
    }

    public async Task<int> CrearAsync(EvaluacionDocenteCrear peticion)
    {
        var doc = await _docenteRepositorio.ObtenerPorCedulaAsync(peticion.Docente!.Value);
        if (doc is null)
        {
            throw new ArgumentException(
                $"El docente con cédula {peticion.Docente.Value} no existe o no está activo.");
        }

        return await _repositorio.CrearAsync(peticion);
    }

    public async Task ReemplazarAsync(int id, EvaluacionDocenteReemplazo peticion)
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
                $"No existe una evaluación docente activa con id {id}.");
        }
    }

    public async Task ActualizarAsync(int id, EvaluacionDocenteActualizar peticion)
    {
        if (!peticion.Calificacion.HasValue
            && peticion.Semestre is null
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
                $"No existe una evaluación docente activa con id {id}.");
        }
    }

    public async Task EliminarLogicoAsync(int id)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(id);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una evaluación docente activa con id {id}.");
        }
    }
}
