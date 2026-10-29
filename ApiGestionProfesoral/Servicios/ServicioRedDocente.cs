using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioRedDocente : IRedDocenteServicio
{
    private readonly IRedDocenteRepositorio _repositorio;
    private readonly IDocenteRepositorio _docenteRepositorio;
    private readonly IRedRepositorio _redRepositorio;

    public ServicioRedDocente(
        IRedDocenteRepositorio repositorio,
        IDocenteRepositorio docenteRepositorio,
        IRedRepositorio redRepositorio)
    {
        _repositorio = repositorio;
        _docenteRepositorio = docenteRepositorio;
        _redRepositorio = redRepositorio;
    }

    public async Task<List<RedDocente>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<RedDocente> ObtenerPorClaveAsync(int red, int docente)
    {
        var registro = await _repositorio.ObtenerPorClaveAsync(red, docente);

        if (registro is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una relación activa entre red {red} y docente {docente}.");
        }

        return registro;
    }

    public async Task CrearAsync(RedDocenteCrear peticion)
    {
        var docente = await _docenteRepositorio.ObtenerPorCedulaAsync(peticion.Docente!.Value);

        if (docente is null)
        {
            throw new ArgumentException(
                $"El docente con cédula {peticion.Docente.Value} no existe o no está activo.");
        }

        var red = await _redRepositorio.ObtenerPorIdrAsync(peticion.Red!.Value);

        if (red is null)
        {
            throw new ArgumentException(
                $"La red con idr {peticion.Red.Value} no existe o no está activa.");
        }

        try
        {
            await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe una relación activa entre la red {peticion.Red.Value} y el docente {peticion.Docente.Value}.");
        }
    }

    public async Task ActualizarAsync(int red, int docente, RedDocenteActualizar peticion)
    {
        var actualizado = await _repositorio.ActualizarAsync(red, docente, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una relación activa entre red {red} y docente {docente}.");
        }
    }

    public async Task EliminarLogicoAsync(int red, int docente)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(red, docente);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una relación activa entre red {red} y docente {docente}.");
        }
    }
}
