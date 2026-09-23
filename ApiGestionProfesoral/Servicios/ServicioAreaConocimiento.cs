using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioAreaConocimiento
    : IAreaConocimientoServicio
{
    private readonly IAreaConocimientoRepositorio _repositorio;

    public ServicioAreaConocimiento(
        IAreaConocimientoRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<AreaConocimiento>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<AreaConocimiento> ObtenerPorIdAsync(string id)
    {
        var area = await _repositorio.ObtenerPorIdAsync(id);

        if (area is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un área de conocimiento activa con id '{id}'.");
        }

        return area;
    }

    public async Task CrearAsync(AreaConocimientoCrear peticion)
    {
        try
        {
            await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe un área de conocimiento con id '{peticion.Id}'.");
        }
    }

    public async Task ReemplazarAsync(
        string id,
        AreaConocimientoReemplazo peticion)
    {
        var actualizado = await _repositorio.ReemplazarAsync(
            id,
            peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un área de conocimiento activa con id '{id}'.");
        }
    }

    public async Task ActualizarAsync(
        string id,
        AreaConocimientoActualizar peticion)
    {
        if (peticion.GranArea is null
            && peticion.Area is null
            && peticion.Disciplina is null)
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
                $"No existe un área de conocimiento activa con id '{id}'.");
        }
    }

    public async Task EliminarLogicoAsync(string id)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(id);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un área de conocimiento activa con id '{id}'.");
        }
    }
}