using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioUsuario : IServicioUsuario
{
    private const int FactorHash = 11;

    private readonly IRepositorioUsuario _repositorio;
    private readonly IRepositorioRol _rolRepositorio;

    public ServicioUsuario(
        IRepositorioUsuario repositorio,
        IRepositorioRol rolRepositorio)
    {
        _repositorio = repositorio;
        _rolRepositorio = rolRepositorio;
    }

    public async Task<List<UsuarioRespuesta>> ObtenerTodosAsync()
    {
        var usuarios = await _repositorio.ObtenerTodosAsync();

        return usuarios.Select(Mapear).ToList();
    }

    public async Task<UsuarioRespuesta> ObtenerPorIdAsync(int id)
    {
        var usuario = await ObtenerUsuarioAsync(id);

        return Mapear(usuario);
    }

    public async Task<int> CrearAsync(UsuarioCrear peticion)
    {
        if (peticion.RolId.HasValue)
        {
            await ValidarRolAsync(peticion.RolId.Value);
        }

        var hash = BCrypt.Net.BCrypt.HashPassword(peticion.Password, FactorHash);

        try
        {
            return await _repositorio.CrearAsync(peticion, hash);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                "Ya existe un usuario con el mismo username o email.");
        }
    }

    public async Task ReemplazarAsync(int id, UsuarioReemplazo peticion)
    {
        await ObtenerUsuarioAsync(id);

        var hash = string.IsNullOrWhiteSpace(peticion.Password)
            ? null
            : BCrypt.Net.BCrypt.HashPassword(peticion.Password, FactorHash);

        try
        {
            var actualizado = await _repositorio.ReemplazarAsync(id, peticion, hash);

            if (!actualizado)
            {
                throw new NoEncontradoExcepcion(
                    $"No existe un usuario activo con id {id}.");
            }
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                "Ya existe un usuario con el mismo email.");
        }
    }

    public async Task ActualizarAsync(int id, UsuarioActualizar peticion)
    {
        if (peticion.Email is null
            && peticion.NombreCompleto is null
            && peticion.Password is null
            && !peticion.Activo.HasValue)
        {
            throw new ArgumentException("PATCH debe incluir al menos un campo.");
        }

        await ObtenerUsuarioAsync(id);

        var hash = string.IsNullOrWhiteSpace(peticion.Password)
            ? null
            : BCrypt.Net.BCrypt.HashPassword(peticion.Password, FactorHash);

        try
        {
            var actualizado = await _repositorio.ActualizarAsync(id, peticion, hash);

            if (!actualizado)
            {
                throw new NoEncontradoExcepcion(
                    $"No existe un usuario con id {id}.");
            }
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                "Ya existe un usuario con el mismo email.");
        }
    }

    public async Task EliminarLogicoAsync(int id)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(id);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un usuario activo con id {id}.");
        }
    }

    public async Task<List<string>> ObtenerRolesAsync(int id)
    {
        await ObtenerUsuarioAsync(id);

        return await _repositorio.ObtenerRolesAsync(id);
    }

    public async Task AsignarRolAsync(int id, int rolId)
    {
        await ObtenerUsuarioAsync(id);
        await ValidarRolAsync(rolId);

        try
        {
            await _repositorio.AsignarRolAsync(id, rolId);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                "El usuario ya tiene asignado ese rol.");
        }
    }

    public async Task RemoverRolAsync(int id, int rolId)
    {
        await ObtenerUsuarioAsync(id);

        var removido = await _repositorio.RemoverRolAsync(id, rolId);

        if (!removido)
        {
            throw new NoEncontradoExcepcion(
                "El usuario no tiene asignado ese rol.");
        }
    }

    private async Task<Usuario> ObtenerUsuarioAsync(int id)
    {
        var usuario = await _repositorio.ObtenerPorIdAsync(id);

        if (usuario is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un usuario activo con id {id}.");
        }

        return usuario;
    }

    private async Task ValidarRolAsync(int rolId)
    {
        var rol = await _rolRepositorio.ObtenerPorIdAsync(rolId);

        if (rol is null || !rol.Activo)
        {
            throw new ArgumentException(
                $"El rol con id {rolId} no existe o no está activo.");
        }
    }

    private static UsuarioRespuesta Mapear(Usuario usuario)
    {
        return new UsuarioRespuesta
        {
            Id = usuario.Id,
            Username = usuario.Username,
            Email = usuario.Email,
            NombreCompleto = usuario.NombreCompleto,
            Activo = usuario.Activo,
            FechaCreacion = usuario.FechaCreacion,
            FechaActualizacion = usuario.FechaActualizacion,
            Roles = usuario.Roles
        };
    }
}
