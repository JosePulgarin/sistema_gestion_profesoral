using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Repositorios;

namespace ApiGestionProfesoral.Servicios;

public class ServicioLineaInvestigacion : ILineaInvestigacionServicio
{
    private readonly ILineaInvestigacionRepositorio _repositorio;

    public ServicioLineaInvestigacion(ILineaInvestigacionRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<LineaInvestigacion>> ListarAsync(int limite)
    {
        if (limite <= 0)
        {
            throw new ArgumentException("El límite debe ser un entero mayor que cero.");
        }
        return await _repositorio.ObtenerTodosAsync(limite);
    }

    public async Task<LineaInvestigacion> ObtenerAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("El id debe ser un entero mayor que cero.");
        }

        var linea = await _repositorio.ObtenerPorIdAsync(id);
        if (linea == null)
        {
            throw new NoEncontradoExcepcion($"No existe una línea de investigación con id = {id}");
        }
        return linea;
    }

    public async Task<int> CrearAsync(LineaInvestigacion linea)
    {
        linea.Nombre = linea.Nombre.Trim();
        if (string.IsNullOrEmpty(linea.Nombre))
        {
            throw new ArgumentException("El nombre de la línea de investigación no puede estar vacío.");
        }
        return await _repositorio.CrearAsync(linea);
    }

    public async Task<int> ActualizarAsync(int id, Dictionary<string, object> datos)
    {
        if (id <= 0)
        {
            throw new ArgumentException("El id debe ser un entero mayor que cero.");
        }

        if (datos.Count == 0)
        {
            throw new ArgumentException("No se envió ningún campo para actualizar.");
        }

        var filasAfectadas = await _repositorio.ActualizarAsync(id, datos);
        if (filasAfectadas == 0)
        {
            throw new NoEncontradoExcepcion($"No existe una línea de investigación con id = {id}");
        }
        return filasAfectadas;
    }

    public async Task<int> EliminarAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("El id debe ser un entero mayor que cero.");
        }

        var filasEliminadas = await _repositorio.EliminarAsync(id);
        if (filasEliminadas == 0)
        {
            throw new NoEncontradoExcepcion($"No existe una línea de investigación con id = {id} o ya está inactiva.");
        }
        return filasEliminadas;
    }
}