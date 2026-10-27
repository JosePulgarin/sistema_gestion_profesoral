using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/estudios_realizados")]
public class EstudiosRealizadosController : ControllerBase
{
    private readonly IEstudiosRealizadosServicio _servicio;

    public EstudiosRealizadosController(IEstudiosRealizadosServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var estudios = await _servicio.ObtenerTodosAsync();
        return Ok(estudios);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var estudio = await _servicio.ObtenerPorIdAsync(id);
        return Ok(estudio);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] EstudiosRealizadosCrear peticion)
    {
        await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = peticion.Id },
            new { id = peticion.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(
        int id,
        [FromBody] EstudiosRealizadosReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(id, peticion);
        return Ok();
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] EstudiosRealizadosActualizar peticion)
    {
        await _servicio.ActualizarAsync(id, peticion);
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.EliminarLogicoAsync(id);
        return NoContent();
    }
}
