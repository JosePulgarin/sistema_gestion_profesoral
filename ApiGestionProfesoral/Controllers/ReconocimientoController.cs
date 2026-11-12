using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/reconocimiento")]
[Authorize(Roles = "Administrador,Consulta")]
public class ReconocimientoController : ControllerBase
{
    private readonly IReconocimientoServicio _servicio;

    public ReconocimientoController(IReconocimientoServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var reconocimientos = await _servicio.ObtenerTodosAsync();
        return Ok(reconocimientos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var reconocimiento = await _servicio.ObtenerPorIdAsync(id);
        return Ok(reconocimiento);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] ReconocimientoCrear peticion)
    {
        var nuevoId = await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = nuevoId },
            new { id = nuevoId });
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(
        int id,
        [FromBody] ReconocimientoReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(id, peticion);
        return Ok();
    }

    [Authorize(Roles = "Administrador")]
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] ReconocimientoActualizar peticion)
    {
        await _servicio.ActualizarAsync(id, peticion);
        return Ok();
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.EliminarLogicoAsync(id);
        return NoContent();
    }
}
