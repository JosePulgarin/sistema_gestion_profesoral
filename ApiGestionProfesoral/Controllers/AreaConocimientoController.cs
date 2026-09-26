using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/area_conocimiento")]
public class AreaConocimientoController : ControllerBase
{
    private readonly IAreaConocimientoServicio _servicio;

    public AreaConocimientoController(
        IAreaConocimientoServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var areas = await _servicio.ObtenerTodosAsync();

        return Ok(areas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(string id)
    {
        var area = await _servicio.ObtenerPorIdAsync(id);

        return Ok(area);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] AreaConocimientoCrear peticion)
    {
        await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = peticion.Id },
            new { id = peticion.Id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Reemplazar(
        string id,
        [FromBody] AreaConocimientoReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(id, peticion);

        return Ok();
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Actualizar(
        string id,
        [FromBody] AreaConocimientoActualizar peticion)
    {
        await _servicio.ActualizarAsync(id, peticion);

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(string id)
    {
        await _servicio.EliminarLogicoAsync(id);

        return NoContent();
    }
}