using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioApoyoProfesoral : IApoyoProfesoralServicio
{
    private readonly IApoyoProfesoralRepositorio _repositorio;
    private readonly IEstudiosRealizadosRepositorio _estudiosRepositorio;

    public ServicioApoyoProfesoral(
        IApoyoProfesoralRepositorio repositorio,
        IEstudiosRealizadosRepositorio estudiosRepositorio)
    {
        _repositorio = repositorio;
        _estudiosRepositorio = estudiosRepositorio;
    }

    public async Task<List<ApoyoProfesoral>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<ApoyoProfesoral> ObtenerPorIdAsync(int estudios)
    {
        var apoyo = await _repositorio.ObtenerPorIdAsync(estudios);

        if (apoyo is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un apoyo profesoral activo para el estudio con id {estudios}.");
        }

        return apoyo;
    }

    public async Task CrearAsync(ApoyoProfesoralCrear peticion)
    {
        var estudio = await _estudiosRepositorio.ObtenerPorIdAsync(peticion.Estudios!.Value);

        if (estudio is null)
        {
            throw new ArgumentException(
                $"El estudio con id {peticion.Estudios.Value} no existe o no está activo.");
        }

        try
        {
            await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"El estudio {peticion.Estudios.Value} ya tiene un apoyo profesoral registrado.");
        }
    }

    public async Task ReemplazarAsync(int estudios, ApoyoProfesoralReemplazo peticion)
    {
        var actualizado = await _repositorio.ReemplazarAsync(estudios, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un apoyo profesoral activo para el estudio con id {estudios}.");
        }
    }

    public async Task ActualizarAsync(int estudios, ApoyoProfesoralActualizar peticion)
    {
        if (peticion.ConApoyo is null
            && peticion.Institucion is null
            && peticion.Tipo is null)
        {
            throw new ArgumentException("El cuerpo no puede estar vacío.");
        }

        var actualizado = await _repositorio.ActualizarAsync(estudios, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un apoyo profesoral activo para el estudio con id {estudios}.");
        }
    }

    public async Task EliminarLogicoAsync(int estudios)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(estudios);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un apoyo profesoral activo para el estudio con id {estudios}.");
        }
    }
}
