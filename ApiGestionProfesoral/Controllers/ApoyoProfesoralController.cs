using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/apoyo_profesoral")]
public class ApoyoProfesoralController : ControllerBase
{
    private readonly IApoyoProfesoralServicio _servicio;

    public ApoyoProfesoralController(IApoyoProfesoralServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var apoyos = await _servicio.ObtenerTodosAsync();
        return Ok(apoyos);
    }

    [HttpGet("{estudios:int}")]
    public async Task<IActionResult> ObtenerPorId(int estudios)
    {
        var apoyo = await _servicio.ObtenerPorIdAsync(estudios);
        return Ok(apoyo);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] ApoyoProfesoralCrear peticion)
    {
        await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { estudios = peticion.Estudios },
            new { estudios = peticion.Estudios });
    }

    [HttpPut("{estudios:int}")]
    public async Task<IActionResult> Reemplazar(
        int estudios,
        [FromBody] ApoyoProfesoralReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(estudios, peticion);
        return Ok();
    }

    [HttpPatch("{estudios:int}")]
    public async Task<IActionResult> Actualizar(
        int estudios,
        [FromBody] ApoyoProfesoralActualizar peticion)
    {
        await _servicio.ActualizarAsync(estudios, peticion);
        return Ok();
    }

    [HttpDelete("{estudios:int}")]
    public async Task<IActionResult> Eliminar(int estudios)
    {
        await _servicio.EliminarLogicoAsync(estudios);
        return NoContent();
    }
}
