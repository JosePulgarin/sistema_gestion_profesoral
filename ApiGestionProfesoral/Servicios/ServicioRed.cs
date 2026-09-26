using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioRed : IRedServicio
{
    private readonly IRedRepositorio _repositorio;

    public ServicioRed(IRedRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Red>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<Red> ObtenerPorIdrAsync(int idr)
    {
        var red = await _repositorio.ObtenerPorIdrAsync(idr);

        if (red is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una red activa con idr {idr}.");
        }

        return red;
    }

    public async Task CrearAsync(RedCrear peticion)
    {
        try
        {
            await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe una red con idr {peticion.Idr}.");
        }
    }

    public async Task ReemplazarAsync(
        int idr,
        RedReemplazo peticion)
    {
        var actualizado = await _repositorio.ReemplazarAsync(
            idr,
            peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una red activa con idr {idr}.");
        }
    }

    public async Task ActualizarAsync(
        int idr,
        RedActualizar peticion)
    {
        if (peticion.Nombre is null
            && peticion.Url is null
            && peticion.Pais is null)
        {
            throw new ArgumentException(
                "PATCH debe incluir al menos un campo.");
        }

        var actualizado = await _repositorio.ActualizarAsync(
            idr,
            peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una red activa con idr {idr}.");
        }
    }

    public async Task EliminarLogicoAsync(int idr)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(idr);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una red activa con idr {idr}.");
        }
    }
}