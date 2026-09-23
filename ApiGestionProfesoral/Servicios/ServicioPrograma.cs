using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioPrograma : IProgramaServicio
{
    private readonly IProgramaRepositorio _repositorio;

    public ServicioPrograma(IProgramaRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Programa>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<Programa> ObtenerPorIdAsync(int id)
    {
        var programa = await _repositorio.ObtenerPorIdAsync(id);

        if (programa is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un programa activo con id {id}.");
        }

        return programa;
    }

    public async Task CrearAsync(ProgramaCrear peticion)
    {
        try
        {
            await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe un programa con id {peticion.Id}.");
        }
    }

    public async Task ReemplazarAsync(
        int id,
        ProgramaReemplazo peticion)
    {
        var actualizado = await _repositorio.ReemplazarAsync(
            id,
            peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un programa activo con id {id}.");
        }
    }

    public async Task ActualizarAsync(
        int id,
        ProgramaActualizar peticion)
    {
        if (peticion.Nombre is null
            && peticion.Tipo is null
            && peticion.Nivel is null
            && peticion.FechaCreacion is null
            && peticion.FechaCierre is null
            && peticion.NumeroCohortes is null
            && peticion.CantGraduados is null
            && peticion.FechaActualizacion is null
            && peticion.Ciudad is null
            && peticion.Facultad is null)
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
                $"No existe un programa activo con id {id}.");
        }
    }

    public async Task EliminarLogicoAsync(int id)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(id);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un programa activo con id {id}.");
        }
    }
}