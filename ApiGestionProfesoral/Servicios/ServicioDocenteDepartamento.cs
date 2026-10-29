using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Repositorios;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Servicios;

public class ServicioDocenteDepartamento : IDocenteDepartamentoServicio
{
    private readonly IDocenteDepartamentoRepositorio _repositorio;
    private readonly IDocenteRepositorio _docenteRepositorio;
    private readonly IProgramaRepositorio _programaRepositorio;

    public ServicioDocenteDepartamento(
        IDocenteDepartamentoRepositorio repositorio,
        IDocenteRepositorio docenteRepositorio,
        IProgramaRepositorio programaRepositorio)
    {
        _repositorio = repositorio;
        _docenteRepositorio = docenteRepositorio;
        _programaRepositorio = programaRepositorio;
    }

    public async Task<List<DocenteDepartamento>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task<DocenteDepartamento> ObtenerPorClaveAsync(int docente, int departamento)
    {
        var registro = await _repositorio.ObtenerPorClaveAsync(docente, departamento);

        if (registro is null)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una relación activa entre docente {docente} y departamento {departamento}.");
        }

        return registro;
    }

    public async Task CrearAsync(DocenteDepartamentoCrear peticion)
    {
        var docente = await _docenteRepositorio.ObtenerPorCedulaAsync(peticion.Docente!.Value);

        if (docente is null)
        {
            throw new ArgumentException(
                $"El docente con cédula {peticion.Docente.Value} no existe o no está activo.");
        }

        var programa = await _programaRepositorio.ObtenerPorIdAsync(peticion.Departamento!.Value);

        if (programa is null)
        {
            throw new ArgumentException(
                $"El programa/departamento con id {peticion.Departamento.Value} no existe o no está activo.");
        }

        try
        {
            await _repositorio.CrearAsync(peticion);
        }
        catch (SqlException excepcion)
            when (excepcion.Number is 2627 or 2601)
        {
            throw new ArgumentException(
                $"Ya existe una relación activa entre el docente {peticion.Docente.Value} y el departamento {peticion.Departamento.Value}.");
        }
    }

    public async Task ActualizarAsync(int docente, int departamento, DocenteDepartamentoActualizar peticion)
    {
        var actualizado = await _repositorio.ActualizarAsync(docente, departamento, peticion);

        if (!actualizado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una relación activa entre docente {docente} y departamento {departamento}.");
        }
    }

    public async Task EliminarLogicoAsync(int docente, int departamento)
    {
        var eliminado = await _repositorio.EliminarLogicoAsync(docente, departamento);

        if (!eliminado)
        {
            throw new NoEncontradoExcepcion(
                $"No existe una relación activa entre docente {docente} y departamento {departamento}.");
        }
    }
}
