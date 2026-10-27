using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioEstudioAc : IEstudioAcServicio
{
    private readonly IEstudioAcRepositorio _repositorio;
    private readonly IEstudiosRealizadosRepositorio _estudiosRepositorio;
    private readonly IAreaConocimientoRepositorio _areaRepositorio;

    public ServicioEstudioAc(
        IEstudioAcRepositorio repositorio,
        IEstudiosRealizadosRepositorio estudiosRepositorio,
        IAreaConocimientoRepositorio areaRepositorio)
    {
        _repositorio = repositorio;
        _estudiosRepositorio = estudiosRepositorio;
        _areaRepositorio = areaRepositorio;
    }

    public async Task<List<EstudioAc>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<EstudioAc> ObtenerPorClaveAsync(int estudio, string areaConocimiento)
    {
        var registro = await _repositorio.ObtenerPorClaveAsync(estudio, areaConocimiento);

        if (registro is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una relación activa entre estudio {estudio} y área {areaConocimiento}.");
        }

        return registro;
    }

    public async Task CrearAsync(EstudioAcCrear peticion)
    {
        var estudio = await _estudiosRepositorio.ObtenerPorIdAsync(peticion.Estudio!.Value);

        if (estudio is null)
        {
            throw new ArgumentException(
                $"El estudio con id {peticion.Estudio.Value} no existe o no está activo.");
        }

        var area = await _areaRepositorio.ObtenerPorIdAsync(peticion.AreaConocimiento);

        if (area is null)
        {
            throw new ArgumentException(
                $"El área de conocimiento '{peticion.AreaConocimiento}' no existe o no está activa.");
        }

        try
        {
            await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe una relación activa entre el estudio {peticion.Estudio.Value} y el área '{peticion.AreaConocimiento}'.");
        }
    }

    public async Task EliminarLogicoAsync(int estudio, string areaConocimiento)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(estudio, areaConocimiento);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una relación activa entre estudio {estudio} y área {areaConocimiento}.");
        }
    }
}
