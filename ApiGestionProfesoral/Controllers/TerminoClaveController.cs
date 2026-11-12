using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/termino_clave")]
[Authorize(Roles = "Administrador,Consulta")]
public class TerminoClaveController : ControllerBase
{
    private readonly ITerminoClaveServicio _servicio;

    public TerminoClaveController(
        ITerminoClaveServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var terminos = await _servicio.ObtenerTodosAsync();

        return Ok(terminos);
    }

    [HttpGet("{termino}")]
    public async Task<IActionResult> ObtenerPorTermino(
        string termino)
    {
        var terminoClave = await _servicio
            .ObtenerPorTerminoAsync(termino);

        return Ok(terminoClave);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] TerminoClaveCrear peticion)
    {
        await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorTermino),
            new { termino = peticion.Termino },
            new { termino = peticion.Termino });
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{termino}")]
    public async Task<IActionResult> Reemplazar(
        string termino,
        [FromBody] TerminoClaveReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(termino, peticion);

        return Ok();
    }

    [Authorize(Roles = "Administrador")]
    [HttpPatch("{termino}")]
    public async Task<IActionResult> Actualizar(
        string termino,
        [FromBody] TerminoClaveActualizar peticion)
    {
        await _servicio.ActualizarAsync(termino, peticion);

        return Ok();
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{termino}")]
    public async Task<IActionResult> Eliminar(string termino)
    {
        await _servicio.EliminarLogicoAsync(termino);

        return NoContent();
    }
}