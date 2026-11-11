using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/rol")]
[Authorize(Roles = "Administrador")]
public class RolController : ControllerBase
{
    private readonly IServicioRol _servicio;

    public RolController(IServicioRol servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var roles = await _servicio.ObtenerTodosAsync();
        return Ok(roles);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var rol = await _servicio.ObtenerPorIdAsync(id);
        return Ok(rol);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] RolCrear peticion)
    {
        var id = await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id },
            new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(
        int id,
        [FromBody] RolReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(id, peticion);
        return Ok(new { mensaje = "Rol actualizado correctamente." });
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] RolActualizar peticion)
    {
        await _servicio.ActualizarAsync(id, peticion);
        return Ok(new { mensaje = "Rol actualizado correctamente." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.EliminarLogicoAsync(id);
        return NoContent();
    }
}
