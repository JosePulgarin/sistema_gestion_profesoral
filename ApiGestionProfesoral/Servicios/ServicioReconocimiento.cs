using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;

namespace ApiGestionProfesoral.Servicios;

public class ServicioReconocimiento : IReconocimientoServicio
{
    private readonly IReconocimientoRepositorio _repositorio;
    private readonly IDocenteRepositorio _docenteRepositorio;

    public ServicioReconocimiento(
        IReconocimientoRepositorio repositorio,
        IDocenteRepositorio docenteRepositorio)
    {
        _repositorio = repositorio;
        _docenteRepositorio = docenteRepositorio;
    }

    public async Task<List<Reconocimiento>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<Reconocimiento> ObtenerPorIdAsync(int id)
    {
        var reconocimiento = await _repositorio.ObtenerPorIdAsync(id);

        if (reconocimiento is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un reconocimiento activo con id {id}.");
        }

        return reconocimiento;
    }

    public async Task<int> CrearAsync(ReconocimientoCrear peticion)
    {
        var doc = await _docenteRepositorio.ObtenerPorCedulaAsync(peticion.Docente!.Value);
        if (doc is null)
        {
            throw new ArgumentException(
                $"El docente con cédula {peticion.Docente.Value} no existe o no está activo.");
        }

        return await _repositorio.CrearAsync(peticion);
    }

    public async Task ReemplazarAsync(int id, ReconocimientoReemplazo peticion)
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
                $"No existe un reconocimiento activo con id {id}.");
        }
    }

    public async Task ActualizarAsync(int id, ReconocimientoActualizar peticion)
    {
        if (peticion.Tipo is null
            && peticion.Fecha is null
            && peticion.Institucion is null
            && peticion.Nombre is null
            && peticion.Ambito is null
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
                $"No existe un reconocimiento activo con id {id}.");
        }
    }

    public async Task EliminarLogicoAsync(int id)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(id);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un reconocimiento activo con id {id}.");
        }
    }
}
