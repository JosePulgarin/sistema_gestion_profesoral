using ApiGestionProfesoral.Peticiones.Analitica;
using ApiGestionProfesoral.Repositorios;

namespace ApiGestionProfesoral.Servicios;

public class ServicioAnalitica : IServicioAnalitica
{
    private readonly IRepositorioAnalitica _repositorio;

    public ServicioAnalitica(IRepositorioAnalitica repositorio)
    {
        _repositorio = repositorio;
    }

    public Task<List<DocentesBecadosProgramaDto>> ObtenerDocentesBecadosPorProgramaAsync()
        => _repositorio.ObtenerDocentesBecadosPorProgramaAsync();

    public Task<List<FormacionAreaConocimientoDto>> ObtenerFormacionPorAreaConocimientoAsync()
        => _repositorio.ObtenerFormacionPorAreaConocimientoAsync();

    public Task<List<RendimientoHistoricoProgramaDto>> ObtenerRendimientoHistoricoProgramaAsync()
        => _repositorio.ObtenerRendimientoHistoricoProgramaAsync();

    public Task<List<RedesInternacionalesProgramaDto>> ObtenerRedesInternacionalesProgramaAsync()
        => _repositorio.ObtenerRedesInternacionalesProgramaAsync();

    public Task<List<AlineacionInteresesInvestigacionDto>> ObtenerAlineacionInteresesInvestigacionAsync()
        => _repositorio.ObtenerAlineacionInteresesInvestigacionAsync();

    public Task<List<ReconocimientosProgramaDto>> ObtenerReconocimientosPorProgramaAsync()
        => _repositorio.ObtenerReconocimientosPorProgramaAsync();

    public Task<List<ApoyosProfesoralesInversionDto>> ObtenerApoyosProfesoralesInversionAsync()
        => _repositorio.ObtenerApoyosProfesoralesInversionAsync();

    public Task<List<ExperienciaVsEscalafonDto>> ObtenerExperienciaVsEscalafonAsync()
        => _repositorio.ObtenerExperienciaVsEscalafonAsync();

    public Task<List<BecariosLineaInvestigacionDto>> ObtenerBecariosLineaInvestigacionAsync()
        => _repositorio.ObtenerBecariosLineaInvestigacionAsync();

    public Task<List<DistincionesVsEvaluacionDto>> ObtenerDistincionesVsEvaluacionAsync()
        => _repositorio.ObtenerDistincionesVsEvaluacionAsync();
}
