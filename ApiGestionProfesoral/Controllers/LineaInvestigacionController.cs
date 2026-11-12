using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/linea_investigacion")]
[Authorize(Roles = "Administrador,Consulta")]
public class LineaInvestigacionController : ControllerBase
{
    private readonly ILineaInvestigacionServicio _servicio;

    public LineaInvestigacionController(
        ILineaInvestigacionServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var lineas = await _servicio.ObtenerTodosAsync();

        return Ok(lineas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var linea = await _servicio.ObtenerPorIdAsync(id);

        return Ok(linea);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] LineaInvestigacionCrear peticion)
    {
        var id = await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id },
            new { id });
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(
        int id,
        [FromBody] LineaInvestigacionReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(id, peticion);

        return Ok();
    }

    [Authorize(Roles = "Administrador")]
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] LineaInvestigacionActualizar peticion)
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