using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/red_docente")]
public class RedDocenteController : ControllerBase
{
    private readonly IRedDocenteServicio _servicio;

    public RedDocenteController(IRedDocenteServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var registros = await _servicio.ObtenerTodosAsync();
        return Ok(registros);
    }

    [HttpGet("{red:int}/{docente:int}")]
    public async Task<IActionResult> ObtenerPorClave(int red, int docente)
    {
        var registro = await _servicio.ObtenerPorClaveAsync(red, docente);
        return Ok(registro);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] RedDocenteCrear peticion)
    {
        await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorClave),
            new { red = peticion.Red, docente = peticion.Docente },
            new { red = peticion.Red, docente = peticion.Docente });
    }

    [HttpPatch("{red:int}/{docente:int}")]
    public async Task<IActionResult> Actualizar(int red, int docente, [FromBody] RedDocenteActualizar peticion)
    {
        await _servicio.ActualizarAsync(red, docente, peticion);
        return Ok(new { mensaje = "Relación actualizada correctamente." });
    }

    [HttpDelete("{red:int}/{docente:int}")]
    public async Task<IActionResult> Eliminar(int red, int docente)
    {
        await _servicio.EliminarLogicoAsync(red, docente);
        return NoContent();
    }
}
