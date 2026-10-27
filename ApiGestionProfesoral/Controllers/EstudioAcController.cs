using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/estudio_ac")]
public class EstudioAcController : ControllerBase
{
    private readonly IEstudioAcServicio _servicio;

    public EstudioAcController(IEstudioAcServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var registros = await _servicio.ObtenerTodosAsync();
        return Ok(registros);
    }

    [HttpGet("{estudio:int}/{areaConocimiento}")]
    public async Task<IActionResult> ObtenerPorClave(int estudio, string areaConocimiento)
    {
        var registro = await _servicio.ObtenerPorClaveAsync(estudio, areaConocimiento);
        return Ok(registro);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] EstudioAcCrear peticion)
    {
        await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorClave),
            new { estudio = peticion.Estudio, areaConocimiento = peticion.AreaConocimiento },
            new { estudio = peticion.Estudio, area_conocimiento = peticion.AreaConocimiento });
    }

    [HttpDelete("{estudio:int}/{areaConocimiento}")]
    public async Task<IActionResult> Eliminar(int estudio, string areaConocimiento)
    {
        await _servicio.EliminarLogicoAsync(estudio, areaConocimiento);
        return NoContent();
    }
}
