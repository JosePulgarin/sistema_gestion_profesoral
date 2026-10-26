using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/experiecia")]
public class ExperieciaController : ControllerBase
{
    private readonly IExperieciaServicio _servicio;

    public ExperieciaController(IExperieciaServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var experiencias = await _servicio.ObtenerTodosAsync();
        return Ok(experiencias);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var experiencia = await _servicio.ObtenerPorIdAsync(id);
        return Ok(experiencia);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] ExperieciaCrear peticion)
    {
        var nuevoId = await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = nuevoId },
            new { id = nuevoId });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(
        int id,
        [FromBody] ExperieciaReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(id, peticion);
        return Ok();
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] ExperieciaActualizar peticion)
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
