using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioInteresesFuturos : IInteresesFuturosServicio
{
    private readonly IInteresesFuturosRepositorio _repositorio;
    private readonly IDocenteRepositorio _docenteRepositorio;
    private readonly ITerminoClaveRepositorio _terminoRepositorio;

    public ServicioInteresesFuturos(
        IInteresesFuturosRepositorio repositorio,
        IDocenteRepositorio docenteRepositorio,
        ITerminoClaveRepositorio terminoRepositorio)
    {
        _repositorio = repositorio;
        _docenteRepositorio = docenteRepositorio;
        _terminoRepositorio = terminoRepositorio;
    }

    public async Task<List<InteresesFuturos>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<InteresesFuturos> ObtenerPorClaveAsync(int docente, string terminoClave)
    {
        var registro = await _repositorio.ObtenerPorClaveAsync(docente, terminoClave);

        if (registro is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una relación activa entre docente {docente} y término clave {terminoClave}.");
        }

        return registro;
    }

    public async Task CrearAsync(InteresesFuturosCrear peticion)
    {
        var docente = await _docenteRepositorio.ObtenerPorCedulaAsync(peticion.Docente!.Value);

        if (docente is null)
        {
            throw new ArgumentException(
                $"El docente con cédula {peticion.Docente.Value} no existe o no está activo.");
        }

        var termino = await _terminoRepositorio.ObtenerPorTerminoAsync(peticion.TerminoClave);

        if (termino is null)
        {
            throw new ArgumentException(
                $"El término clave '{peticion.TerminoClave}' no existe o no está activo.");
        }

        try
        {
            await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe una relación activa entre el docente {peticion.Docente.Value} y el término clave '{peticion.TerminoClave}'.");
        }
    }

    public async Task EliminarLogicoAsync(int docente, string terminoClave)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(docente, terminoClave);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una relación activa entre docente {docente} y término clave {terminoClave}.");
        }
    }
}
