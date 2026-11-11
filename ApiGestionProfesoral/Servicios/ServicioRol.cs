using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioRol : IServicioRol
{
    private readonly IRepositorioRol _repositorio;

    public ServicioRol(IRepositorioRol repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Rol>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<Rol> ObtenerPorIdAsync(int id)
    {
        var rol = await _repositorio.ObtenerPorIdAsync(id);

        if (rol is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un rol con id {id}.");
        }

        return rol;
    }

    public async Task<int> CrearAsync(RolCrear peticion)
    {
        try
        {
            return await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe un rol con el nombre '{peticion.Nombre}'.");
        }
    }

    public async Task ReemplazarAsync(int id, RolReemplazo peticion)
    {
        try
        {
            var actualizado = await _repositorio.ReemplazarAsync(id, peticion);

            if (!actualizado)
            {
                throw new NoEncontradoExcepcion(
                    $"No existe un rol activo con id {id}.");
            }
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe un rol con el nombre '{peticion.Nombre}'.");
        }
    }

    public async Task ActualizarAsync(int id, RolActualizar peticion)
    {
        if (peticion.Nombre is null
            && peticion.Descripcion is null
            && !peticion.Activo.HasValue)
        {
            throw new ArgumentException("PATCH debe incluir al menos un campo.");
        }

        try
        {
            var actualizado = await _repositorio.ActualizarAsync(id, peticion);

            if (!actualizado)
            {
                throw new NoEncontradoExcepcion(
                    $"No existe un rol con id {id}.");
            }
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe un rol con el nombre '{peticion.Nombre}'.");
        }
    }

    public async Task EliminarLogicoAsync(int id)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(id);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un rol activo con id {id}.");
        }
    }
}
