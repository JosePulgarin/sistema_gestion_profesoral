using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioDocente : IDocenteServicio
{
    private readonly IDocenteRepositorio _repositorio;

    public ServicioDocente(IDocenteRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Docente>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<Docente> ObtenerPorCedulaAsync(int cedula)
    {
        var docente = await _repositorio.ObtenerPorCedulaAsync(cedula);

        if (docente is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un docente activo con cédula {cedula}.");
        }

        return docente;
    }

    public async Task CrearAsync(DocenteCrear peticion)
    {
        try
        {
            await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe un docente con cédula {peticion.Cedula}.");
        }
    }

    public async Task ReemplazarAsync(int cedula, DocenteReemplazo peticion)
    {
        var actualizado = await _repositorio.ReemplazarAsync(cedula, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un docente activo con cédula {cedula}.");
        }
    }

    public async Task ActualizarAsync(int cedula, DocenteActualizar peticion)
    {
        if (peticion.Nombres is null
            && peticion.Apellidos is null
            && peticion.Genero is null
            && peticion.Cargo is null
            && peticion.FechaNacimiento is null
            && peticion.Correo is null
            && peticion.Telefono is null
            && peticion.UrlCvlac is null
            && peticion.FechaActualizacion is null
            && peticion.Escalafon is null
            && peticion.Perfil is null
            && peticion.CatMinciencia is null
            && peticion.ConvMinciencia is null
            && peticion.Nacionalidaad is null
            && !peticion.LineaInvestigacionPrincipal.HasValue)
        {
            throw new ArgumentException("PATCH debe incluir al menos un campo.");
        }

        var actualizado = await _repositorio.ActualizarAsync(cedula, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un docente activo con cédula {cedula}.");
        }
    }

    public async Task EliminarLogicoAsync(int cedula)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(cedula);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe un docente activo con cédula {cedula}.");
        }
    }
}
