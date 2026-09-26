using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioTerminoClave : ITerminoClaveServicio
{
    private readonly ITerminoClaveRepositorio _repositorio;

    public ServicioTerminoClave(
        ITerminoClaveRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<TerminoClave>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<TerminoClave> ObtenerPorTerminoAsync(
        string termino)
    {
        var terminoClave = await _repositorio
            .ObtenerPorTerminoAsync(termino);

        if (terminoClave is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un término clave activo con término '{termino}'.");
        }

        return terminoClave;
    }

    public async Task CrearAsync(TerminoClaveCrear peticion)
    {
        try
        {
            await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe un término clave con término '{peticion.Termino}'.");
        }
    }

    public async Task ReemplazarAsync(
        string termino,
        TerminoClaveReemplazo peticion)
    {
        var actualizado = await _repositorio.ReemplazarAsync(
            termino,
            peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un término clave activo con término '{termino}'.");
        }
    }

    public async Task ActualizarAsync(
        string termino,
        TerminoClaveActualizar peticion)
    {
        if (!peticion.SeEnvioTerminoIngles)
        {
            throw new ArgumentException(
                "PATCH debe incluir al menos un campo.");
        }

        var actualizado = await _repositorio.ActualizarAsync(
            termino,
            peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un término clave activo con término '{termino}'.");
        }
    }

    public async Task EliminarLogicoAsync(string termino)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(
            termino);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un término clave activo con término '{termino}'.");
        }
    }
}