using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/usuario")]
[Authorize(Roles = "Administrador")]
public class UsuarioController : ControllerBase
{
    private readonly IServicioUsuario _servicio;

    public UsuarioController(IServicioUsuario servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var usuarios = await _servicio.ObtenerTodosAsync();
        return Ok(usuarios);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var usuario = await _servicio.ObtenerPorIdAsync(id);
        return Ok(usuario);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] UsuarioCrear peticion)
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
        [FromBody] UsuarioReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(id, peticion);
        return Ok(new { mensaje = "Usuario actualizado correctamente." });
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] UsuarioActualizar peticion)
    {
        await _servicio.ActualizarAsync(id, peticion);
        return Ok(new { mensaje = "Usuario actualizado correctamente." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.EliminarLogicoAsync(id);
        return NoContent();
    }

    [HttpGet("{id:int}/roles")]
    public async Task<IActionResult> ObtenerRoles(int id)
    {
        var roles = await _servicio.ObtenerRolesAsync(id);
        return Ok(roles);
    }

    [HttpPost("{id:int}/roles/{rolId:int}")]
    public async Task<IActionResult> AsignarRol(int id, int rolId)
    {
        await _servicio.AsignarRolAsync(id, rolId);

        return StatusCode(
            StatusCodes.Status201Created,
            new { mensaje = "Rol asignado correctamente." });
    }

    [HttpDelete("{id:int}/roles/{rolId:int}")]
    public async Task<IActionResult> RemoverRol(int id, int rolId)
    {
        await _servicio.RemoverRolAsync(id, rolId);
        return NoContent();
    }
}
