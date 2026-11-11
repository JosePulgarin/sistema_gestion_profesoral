using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/evaluacion_docente")]
[Authorize(Roles = "Administrador,Consulta")]
public class EvaluacionDocenteController : ControllerBase
{
    private readonly IEvaluacionDocenteServicio _servicio;

    public EvaluacionDocenteController(IEvaluacionDocenteServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var evaluaciones = await _servicio.ObtenerTodosAsync();
        return Ok(evaluaciones);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var evaluacion = await _servicio.ObtenerPorIdAsync(id);
        return Ok(evaluacion);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] EvaluacionDocenteCrear peticion)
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
        [FromBody] EvaluacionDocenteReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(id, peticion);
        return Ok();
    }

    [Authorize(Roles = "Administrador")]
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] EvaluacionDocenteActualizar peticion)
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
