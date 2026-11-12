using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/docente_departamento")]
[Authorize(Roles = "Administrador,Consulta")]
public class DocenteDepartamentoController : ControllerBase
{
    private readonly IDocenteDepartamentoServicio _servicio;

    public DocenteDepartamentoController(IDocenteDepartamentoServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var registros = await _servicio.ObtenerTodosAsync();
        return Ok(registros);
    }

    [HttpGet("{docente:int}/{departamento:int}")]
    public async Task<IActionResult> ObtenerPorClave(int docente, int departamento)
    {
        var registro = await _servicio.ObtenerPorClaveAsync(docente, departamento);
        return Ok(registro);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] DocenteDepartamentoCrear peticion)
    {
        await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorClave),
            new { docente = peticion.Docente, departamento = peticion.Departamento },
            new { docente = peticion.Docente, departamento = peticion.Departamento });
    }

    [Authorize(Roles = "Administrador")]
    [HttpPatch("{docente:int}/{departamento:int}")]
    public async Task<IActionResult> Actualizar(int docente, int departamento, [FromBody] DocenteDepartamentoActualizar peticion)
    {
        await _servicio.ActualizarAsync(docente, departamento, peticion);
        return Ok(new { mensaje = "Relación actualizada correctamente." });
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{docente:int}/{departamento:int}")]
    public async Task<IActionResult> Eliminar(int docente, int departamento)
    {
        await _servicio.EliminarLogicoAsync(docente, departamento);
        return NoContent();
    }
}
