using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/red")]
[Authorize(Roles = "Administrador,Consulta")]
public class RedController : ControllerBase
{
    private readonly IRedServicio _servicio;

    public RedController(IRedServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var redes = await _servicio.ObtenerTodosAsync();

        return Ok(redes);
    }

    [HttpGet("{idr:int}")]
    public async Task<IActionResult> ObtenerPorIdr(int idr)
    {
        var red = await _servicio.ObtenerPorIdrAsync(idr);

        return Ok(red);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] RedCrear peticion)
    {
        await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorIdr),
            new { idr = peticion.Idr },
            new { idr = peticion.Idr });
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{idr:int}")]
    public async Task<IActionResult> Reemplazar(
        int idr,
        [FromBody] RedReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(idr, peticion);

        return Ok();
    }

    [Authorize(Roles = "Administrador")]
    [HttpPatch("{idr:int}")]
    public async Task<IActionResult> Actualizar(
        int idr,
        [FromBody] RedActualizar peticion)
    {
        await _servicio.ActualizarAsync(idr, peticion);

        return Ok();
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{idr:int}")]
    public async Task<IActionResult> Eliminar(int idr)
    {
        await _servicio.EliminarLogicoAsync(idr);

        return NoContent();
    }
}