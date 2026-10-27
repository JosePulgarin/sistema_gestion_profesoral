using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/docente")]
public class DocenteController : ControllerBase
{
    private readonly IDocenteServicio _servicio;

    public DocenteController(IDocenteServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var docentes = await _servicio.ObtenerTodosAsync();
        return Ok(docentes);
    }

    [HttpGet("{cedula:int}")]
    public async Task<IActionResult> ObtenerPorCedula(int cedula)
    {
        var docente = await _servicio.ObtenerPorCedulaAsync(cedula);
        return Ok(docente);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] DocenteCrear peticion)
    {
        await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorCedula),
            new { cedula = peticion.Cedula },
            new { cedula = peticion.Cedula });
    }

    [HttpPut("{cedula:int}")]
    public async Task<IActionResult> Reemplazar(
        int cedula,
        [FromBody] DocenteReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(cedula, peticion);
        return Ok();
    }

    [HttpPatch("{cedula:int}")]
    public async Task<IActionResult> Actualizar(
        int cedula,
        [FromBody] DocenteActualizar peticion)
    {
        await _servicio.ActualizarAsync(cedula, peticion);
        return Ok();
    }

    [HttpDelete("{cedula:int}")]
    public async Task<IActionResult> Eliminar(int cedula)
    {
        await _servicio.EliminarLogicoAsync(cedula);
        return NoContent();
    }
}
