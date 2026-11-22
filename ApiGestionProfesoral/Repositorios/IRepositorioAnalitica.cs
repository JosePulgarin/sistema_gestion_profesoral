using ApiGestionProfesoral.Peticiones.Analitica;

namespace ApiGestionProfesoral.Repositorios;

public interface IRepositorioAnalitica
{
    Task<List<DocentesBecadosProgramaDto>> ObtenerDocentesBecadosPorProgramaAsync();
    Task<List<FormacionAreaConocimientoDto>> ObtenerFormacionPorAreaConocimientoAsync();
    Task<List<RendimientoHistoricoProgramaDto>> ObtenerRendimientoHistoricoProgramaAsync();
    Task<List<RedesInternacionalesProgramaDto>> ObtenerRedesInternacionalesProgramaAsync();
    Task<List<AlineacionInteresesInvestigacionDto>> ObtenerAlineacionInteresesInvestigacionAsync();
    Task<List<ReconocimientosProgramaDto>> ObtenerReconocimientosPorProgramaAsync();
    Task<List<ApoyosProfesoralesInversionDto>> ObtenerApoyosProfesoralesInversionAsync();
    Task<List<ExperienciaVsEscalafonDto>> ObtenerExperienciaVsEscalafonAsync();
    Task<List<BecariosLineaInvestigacionDto>> ObtenerBecariosLineaInvestigacionAsync();
    Task<List<DistincionesVsEvaluacionDto>> ObtenerDistincionesVsEvaluacionAsync();
}
