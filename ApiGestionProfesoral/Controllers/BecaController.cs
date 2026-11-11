using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/beca")]
[Authorize(Roles = "Administrador,Consulta")]
public class BecaController : ControllerBase
{
    private readonly IBecaServicio _servicio;

    public BecaController(IBecaServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var becas = await _servicio.ObtenerTodosAsync();
        return Ok(becas);
    }

    [HttpGet("{estudios:int}")]
    public async Task<IActionResult> ObtenerPorId(int estudios)
    {
        var beca = await _servicio.ObtenerPorIdAsync(estudios);
        return Ok(beca);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] BecaCrear peticion)
    {
        await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { estudios = peticion.Estudios },
            new { estudios = peticion.Estudios });
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{estudios:int}")]
    public async Task<IActionResult> Reemplazar(
        int estudios,
        [FromBody] BecaReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(estudios, peticion);
        return Ok();
    }

    [Authorize(Roles = "Administrador")]
    [HttpPatch("{estudios:int}")]
    public async Task<IActionResult> Actualizar(
        int estudios,
        [FromBody] BecaActualizar peticion)
    {
        await _servicio.ActualizarAsync(estudios, peticion);
        return Ok();
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{estudios:int}")]
    public async Task<IActionResult> Eliminar(int estudios)
    {
        await _servicio.EliminarLogicoAsync(estudios);
        return NoContent();
    }
}
