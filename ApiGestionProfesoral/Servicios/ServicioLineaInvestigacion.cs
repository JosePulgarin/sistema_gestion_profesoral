using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;

namespace ApiGestionProfesoral.Servicios;

public sealed class ServicioLineaInvestigacion
    : ILineaInvestigacionServicio
{
    private readonly ILineaInvestigacionRepositorio _repositorio;

    public ServicioLineaInvestigacion(
        ILineaInvestigacionRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IReadOnlyList<LineaInvestigacion>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<LineaInvestigacion> ObtenerPorIdAsync(int id)
    {
        var resultado = await _repositorio.ObtenerPorIdAsync(id);

        if (resultado is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una línea de investigación activa con id {id}.");
        }

        return resultado;
    }

    public async Task<int> CrearAsync(
        LineaInvestigacionCrear peticion)
    {
        return await _repositorio.CrearAsync(peticion);
    }

    public async Task ReemplazarAsync(
        int id,
        LineaInvestigacionReemplazo peticion)
    {
        var actualizado = await _repositorio.ReemplazarAsync(
            id,
            peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una línea de investigación activa con id {id}.");
        }
    }

    public async Task ActualizarAsync(
        int id,
        LineaInvestigacionActualizar peticion)
    {
        if (peticion.Nombre is null
            && peticion.Descripcion is null)
        {
            throw new ArgumentException(
                "PATCH debe incluir al menos un campo.");
        }

        var actualizado = await _repositorio.ActualizarAsync(
            id,
            peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una línea de investigación activa con id {id}.");
        }
    }

    public async Task EliminarLogicoAsync(int id)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(id);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una línea de investigación activa con id {id}.");
        }
    }
}