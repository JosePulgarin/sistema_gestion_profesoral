using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioBeca : IBecaServicio
{
    private readonly IBecaRepositorio _repositorio;
    private readonly IEstudiosRealizadosRepositorio _estudiosRepositorio;

    public ServicioBeca(
        IBecaRepositorio repositorio,
        IEstudiosRealizadosRepositorio estudiosRepositorio)
    {
        _repositorio = repositorio;
        _estudiosRepositorio = estudiosRepositorio;
    }

    public async Task<List<Beca>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<Beca> ObtenerPorIdAsync(int estudios)
    {
        var beca = await _repositorio.ObtenerPorIdAsync(estudios);

        if (beca is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una beca activa para el estudio con id {estudios}.");
        }

        return beca;
    }

    public async Task CrearAsync(BecaCrear peticion)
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
                $"El estudio {peticion.Estudios.Value} ya tiene una beca registrada.");
        }
    }

    public async Task ReemplazarAsync(int estudios, BecaReemplazo peticion)
    {
        var actualizado = await _repositorio.ReemplazarAsync(estudios, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una beca activa para el estudio con id {estudios}.");
        }
    }

    public async Task ActualizarAsync(int estudios, BecaActualizar peticion)
    {
        if (peticion.Tipo is null
            && peticion.Institucion is null
            && peticion.FechaInicio is null
            && peticion.FechaFin is null)
        {
            throw new ArgumentException("El cuerpo no puede estar vacío.");
        }

        var actualizado = await _repositorio.ActualizarAsync(estudios, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una beca activa para el estudio con id {estudios}.");
        }
    }

    public async Task EliminarLogicoAsync(int estudios)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(estudios);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una beca activa para el estudio con id {estudios}.");
        }
    }
}
