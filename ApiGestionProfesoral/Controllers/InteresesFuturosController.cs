using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/intereses_futuros")]
public class InteresesFuturosController : ControllerBase
{
    private readonly IInteresesFuturosServicio _servicio;

    public InteresesFuturosController(IInteresesFuturosServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var registros = await _servicio.ObtenerTodosAsync();
        return Ok(registros);
    }

    [HttpGet("{docente:int}/{terminoClave}")]
    public async Task<IActionResult> ObtenerPorClave(int docente, string terminoClave)
    {
        var registro = await _servicio.ObtenerPorClaveAsync(docente, terminoClave);
        return Ok(registro);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] InteresesFuturosCrear peticion)
    {
        await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorClave),
            new { docente = peticion.Docente, terminoClave = peticion.TerminoClave },
            new { docente = peticion.Docente, termino_clave = peticion.TerminoClave });
    }

    [HttpDelete("{docente:int}/{terminoClave}")]
    public async Task<IActionResult> Eliminar(int docente, string terminoClave)
    {
        await _servicio.EliminarLogicoAsync(docente, terminoClave);
        return NoContent();
    }
}
