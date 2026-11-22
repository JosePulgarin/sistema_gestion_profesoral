using ApiGestionProfesoral.Peticiones.Analitica;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/analitica")]
[Authorize(Roles = "Administrador,Consulta")]
public class AnaliticaController : ControllerBase
{
    private readonly IServicioAnalitica _servicio;

    public AnaliticaController(IServicioAnalitica servicio)
    {
        _servicio = servicio;
    }

    [HttpGet("docentes-becados-programa")]
    [ProducesResponseType(typeof(List<DocentesBecadosProgramaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerDocentesBecadosPorPrograma()
    {
        var datos = await _servicio.ObtenerDocentesBecadosPorProgramaAsync();
        return Ok(datos);
    }

    [HttpGet("formacion-area-conocimiento")]
    [ProducesResponseType(typeof(List<FormacionAreaConocimientoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerFormacionPorAreaConocimiento()
    {
        var datos = await _servicio.ObtenerFormacionPorAreaConocimientoAsync();
        return Ok(datos);
    }

    [HttpGet("rendimiento-historico-programa")]
    [ProducesResponseType(typeof(List<RendimientoHistoricoProgramaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerRendimientoHistoricoPrograma()
    {
        var datos = await _servicio.ObtenerRendimientoHistoricoProgramaAsync();
        return Ok(datos);
    }

    [HttpGet("redes-internacionales-programa")]
    [ProducesResponseType(typeof(List<RedesInternacionalesProgramaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerRedesInternacionalesPrograma()
    {
        var datos = await _servicio.ObtenerRedesInternacionalesProgramaAsync();
        return Ok(datos);
    }

    [HttpGet("alineacion-intereses-investigacion")]
    [ProducesResponseType(typeof(List<AlineacionInteresesInvestigacionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerAlineacionInteresesInvestigacion()
    {
        var datos = await _servicio.ObtenerAlineacionInteresesInvestigacionAsync();
        return Ok(datos);
    }

    [HttpGet("reconocimientos-programa")]
    [ProducesResponseType(typeof(List<ReconocimientosProgramaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerReconocimientosPorPrograma()
    {
        var datos = await _servicio.ObtenerReconocimientosPorProgramaAsync();
        return Ok(datos);
    }

    [HttpGet("apoyos-profesorales-inversion")]
    [ProducesResponseType(typeof(List<ApoyosProfesoralesInversionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerApoyosProfesoralesInversion()
    {
        var datos = await _servicio.ObtenerApoyosProfesoralesInversionAsync();
        return Ok(datos);
    }

    [HttpGet("experiencia-vs-escalafon")]
    [ProducesResponseType(typeof(List<ExperienciaVsEscalafonDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerExperienciaVsEscalafon()
    {
        var datos = await _servicio.ObtenerExperienciaVsEscalafonAsync();
        return Ok(datos);
    }

    [HttpGet("becarios-linea-investigacion")]
    [ProducesResponseType(typeof(List<BecariosLineaInvestigacionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerBecariosLineaInvestigacion()
    {
        var datos = await _servicio.ObtenerBecariosLineaInvestigacionAsync();
        return Ok(datos);
    }

    [HttpGet("distinciones-vs-evaluacion")]
    [ProducesResponseType(typeof(List<DistincionesVsEvaluacionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObtenerDistincionesVsEvaluacion()
    {
        var datos = await _servicio.ObtenerDistincionesVsEvaluacionAsync();
        return Ok(datos);
    }
}
