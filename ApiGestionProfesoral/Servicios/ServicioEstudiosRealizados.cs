using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioEstudiosRealizados : IEstudiosRealizadosServicio
{
    private readonly IEstudiosRealizadosRepositorio _repositorio;
    private readonly IDocenteRepositorio _docenteRepositorio;

    public ServicioEstudiosRealizados(
        IEstudiosRealizadosRepositorio repositorio,
        IDocenteRepositorio docenteRepositorio)
    {
        _repositorio = repositorio;
        _docenteRepositorio = docenteRepositorio;
    }

    public async Task<List<EstudiosRealizados>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<EstudiosRealizados> ObtenerPorIdAsync(int id)
    {
        var estudio = await _repositorio.ObtenerPorIdAsync(id);

        if (estudio is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un estudio activo con id {id}.");
        }

        return estudio;
    }

    public async Task CrearAsync(EstudiosRealizadosCrear peticion)
    {
        var docente = await _docenteRepositorio.ObtenerPorCedulaAsync(peticion.Docente!.Value);

        if (docente is null)
        {
            throw new ArgumentException(
                $"El docente con cédula {peticion.Docente.Value} no existe o no está activo.");
        }

        try
        {
            await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe un estudio con id {peticion.Id!.Value}.");
        }
    }

    public async Task ReemplazarAsync(int id, EstudiosRealizadosReemplazo peticion)
    {
        var docente = await _docenteRepositorio.ObtenerPorCedulaAsync(peticion.Docente!.Value);

        if (docente is null)
        {
            throw new ArgumentException(
                $"El docente con cédula {peticion.Docente.Value} no existe o no está activo.");
        }

        var actualizado = await _repositorio.ReemplazarAsync(id, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un estudio activo con id {id}.");
        }
    }

    public async Task ActualizarAsync(int id, EstudiosRealizadosActualizar peticion)
    {
        if (peticion.Titulo is null
            && peticion.Universidad is null
            && peticion.Fecha is null
            && peticion.Tipo is null
            && peticion.Ciudad is null
            && peticion.Docente is null
            && peticion.InsAcreditada is null
            && peticion.Metodologia is null
            && peticion.PerfilEgresado is null
            && peticion.Pais is null)
        {
            throw new ArgumentException("El cuerpo no puede estar vacío.");
        }

        if (peticion.Docente.HasValue)
        {
            var docente = await _docenteRepositorio.ObtenerPorCedulaAsync(peticion.Docente.Value);

            if (docente is null)
            {
                throw new ArgumentException(
                    $"El docente con cédula {peticion.Docente.Value} no existe o no está activo.");
            }
        }

        var actualizado = await _repositorio.ActualizarAsync(id, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un estudio activo con id {id}.");
        }
    }

    public async Task EliminarLogicoAsync(int id)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(id);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un estudio activo con id {id}.");
        }
    }
}
