using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    private readonly IServicioAuth _servicioAuth;

    public AuthController(IServicioAuth _servicioAuth)
    {
        this._servicioAuth = _servicioAuth;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginRespuesta), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> IniciarSesion([FromBody] LoginPeticion peticion)
    {
        if (!ModelState.IsValid)
        {
            return UnprocessableEntity(ModelState);
        }

        var resultado = await _servicioAuth.IniciarSesionAsync(peticion);

        if (resultado is null)
        {
            return StatusCode(StatusCodes.Status401Unauthorized, new
            {
                estado = 401,
                mensaje = "Credenciales inválidas."
            });
        }

        return Ok(resultado);
    }

    [HttpGet("auth/perfil")]
    [Authorize]
    [ProducesResponseType(typeof(UsuarioPerfilRespuesta), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult ObtenerPerfil()
    {
        var perfil = _servicioAuth.ObtenerPerfil(User);
        return Ok(perfil);
    }

    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult CerrarSesion()
    {
        return Ok(new
        {
            estado = 200,
            mensaje = "Sesión finalizada exitosamente."
        });
    }
}
